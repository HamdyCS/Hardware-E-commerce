# Feature Specification: Customer Registration & Sign-In

**Feature Branch**: `001-customer-registration-sign-in`

**Created**: 2026-12-22

**Status**: Draft

**Input**: User description: "We are create new feature number 1 in epic 1 in Docs/PRD.md. Feature name is Customer Registration & Sign-In. User can sign in with google account.
For create and login using mail service to send token to user using Microsoft identity. Any action needs token like Forget password or sign in with email or create account except login by google. we are use jwt by cookie from backend (Backend read token and refresh token from cookie like my project in github task managments)."

**Clarifications resolved 2026-12-23**:
1. Registration requires full name, email, and password (all required; email uses standard format validation; password minimum defaults to 8 characters as an assumption). Phone number is not collected at registration; the customer must add a phone number to their account before creating an order.
2. Email ownership is verified with an emailed token at sign-up.
3. Email sign-in is two-step: email and password are verified first; only then is a single-use sign-in token emailed; the customer enters that token as the second step to gain access.
4. Google sign-in remains the only flow exempt from emailed tokens.
5. Password recovery uses an emailed reset token.

> **Requirements source**: Satisfies PRD **EPIC 01 – Customer Accounts and Authentication, Feature 1.1 – Customer Registration and Sign-In**: `US-01.1.1` (Register an Account), `US-01.1.2` (Sign In), and business rule `BR-01` (customers must authenticate before completing a purchase). Supports `NFR-02`, `NFR-03`, `NFR-05`, `NFR-06`. BRD references: §7.1.1 (Customer accounts) and §10.2 (checkout requires an authenticated customer account). **No BRD/PRD conflict identified for this feature.**
>
> PRD §14 open decisions referenced: *exact registration fields and identity-verification process*. The user has confirmed registration fields (full name, email, password; phone is added to the account before creating an order), email-token verification at sign-up, two-step email sign-in (password first, emailed token second), email-based password recovery, and Google sign-in. These decisions resolve those two PRD §14 items for this feature. No other PRD §14 item is promoted to an approved requirement by this spec.
>
> **Prototype gate**: This is a customer-facing feature with UI. Per Constitution Principle II, a standalone prototype at `Frontend/Prototypes/customer-registration-sign-in.html` showing the real flow and mobile/tablet/desktop, `en` and `ar` RTL, loading, empty, error, and permission-restricted states MUST be accepted by the user before any production frontend or backend code is written.

## Clarifications

### Session 2026-12-23

- Q: What form should emailed action tokens take for registration verification, email sign-in Step 2, and password reset? → A: 6-digit numeric code entered in the app (single-use, time-limited, attempt-limited).
- Q: How long should a customer session remain valid before re-authentication is required? → A: 15-minute access token and a 30-day rolling refresh token (extended on activity and rotated on use).
- Q: What rules should apply to the required phone number at registration? → A: Phone number is removed from the sign-up form; the customer must add a phone number to their account before creating an order.
- Q: How should the system protect email sign-in Step 1 against repeated wrong-password guessing? → A: Per-email and per-IP rate limit with a temporary cool-down and generic errors.
- Q: When a visitor submits registration again with the same email as an existing pending (unverified) registration, what should happen? → A: Update the pending registration with the new details and send a fresh verification code; older codes stop working and the account remains inactive until verified.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Register a customer account with email verification (Priority: P1)

As a visitor, I want to create a customer account by submitting my full name, email, and password and confirming my email address with a one-time code sent to my email so that I can use customer shopping and order features (`US-01.1.1`).

**Why this priority**: Account registration is the entry point to every authenticated customer capability; without it, customers cannot sign in or complete a purchase.

**Independent Test**: A new visitor can submit full name, email, and password, receive a 6-digit verification code by email, enter it, and end up with an active customer account and signed-in session. This can be tested independently of catalog, cart, and checkout.

**Acceptance Scenarios**:

1. **Given** a visitor with no existing customer account, **When** they submit a valid full name, email, and password and then enter the valid, unexpired 6-digit code sent to their email, **Then** an active customer account is created and the visitor is signed in as that customer.
2. **Given** a visitor has submitted registration details but has not yet confirmed the emailed token, **When** they try to access customer-only features, **Then** no active account or authenticated session exists and they are not granted access.
3. **Given** a pending registration, **When** the visitor submits an expired, already-used, tampered, or wrong-purpose token, **Then** activation is rejected with a clear message, no account becomes active, and the visitor can request a new token.
4. **Given** the submitted email already belongs to a customer account, **When** the visitor attempts to register with that email, **Then** no duplicate account is created, the existing account is not modified, and the visitor is directed to sign in or recover access.
5. **Given** a visitor requests a new verification token while an earlier one is still pending, **When** the new token is issued, **Then** only the latest unexpired token can complete verification and repeated requests are rate-limited.
6. **Given** a visitor submits registration details with a missing required field, an invalid email format, or a password below the minimum requirements, **When** they submit the form, **Then** the submission is rejected with field-level guidance and no account or token is created.
7. **Given** a visitor is on the registration screen, **When** they view the form, **Then** no phone number field is requested; the customer can add a phone number to their account later and must do so before creating an order.
8. **Given** a pending unverified registration exists for an email, **When** the visitor submits registration again with that email and updated full name or password, **Then** the pending registration is updated, all earlier verification codes stop working, a fresh verification code is sent, and the account stays inactive until verified.

---

### User Story 2 - Sign in with Google (Priority: P1)

As a visitor or registered customer, I want to sign in with my Google account so that I can create or access my customer account without needing an emailed token.

**Why this priority**: Google sign-in is a user-confirmed authentication path and the explicit exception to the email-token requirement; it provides the lowest-friction route to an authenticated account.

**Independent Test**: Starting from the sign-in page, a customer can complete Google sign-in with a new or returning Google account and is signed in to a customer account without receiving or entering any email token.

**Acceptance Scenarios**:

1. **Given** a visitor with no customer account and a verified Google account, **When** they complete Google sign-in, **Then** an active individual customer account is created and they are signed in; no email token is required.
2. **Given** a returning customer who previously used Google sign-in, **When** they complete Google sign-in with the same Google account, **Then** they are signed in to the same customer account.
3. **Given** the customer's verified Google email matches an existing customer account, **When** they sign in with Google, **Then** they are signed in to that same account and the Google identity is linked to it; no duplicate account is created.
4. **Given** a customer cancels, denies, or fails the Google sign-in flow, **When** they return to the platform, **Then** no account or session is created, a clear recoverable error is shown, and they can retry.
5. **Given** a Google account does not provide a verified email address, **When** the customer attempts Google sign-in, **Then** sign-in is refused with a clear error and no account is created or accessed.
6. **Given** a customer signs in with Google, **When** the session is established, **Then** the account has customer access only and gains no administrative or employee access.

---

### User Story 3 - Sign in with email and password, then an emailed token (Priority: P1)

As a registered customer, I want to sign in with my email and password and then confirm a one-time token sent to my email so that my account is protected by two verification steps (`US-01.1.2`).

**Why this priority**: Email sign-in is the primary route for customers who registered with email and requires the user-confirmed two-step flow: verify password first, then verify an emailed token.

**Independent Test**: A registered customer enters valid email and password, receives a sign-in token by email, submits it, and gains access. Invalid email/password stops at step 1 without sending a token; an invalid or expired token stops at step 2 without granting access.

**Acceptance Scenarios**:

1. **Given** a registered customer, **When** they submit valid email and password at step 1, **Then** the password step succeeds and a single-use sign-in token is sent to the registered email; the customer does not yet have an authenticated session.
2. **Given** a customer has passed the password step and holds the valid, unexpired, unused token sent to the registered email, **When** they submit the token at step 2, **Then** they are granted access to their customer account and the token is consumed.
3. **Given** a customer submits an invalid password or an unregistered email at step 1, **When** they attempt to sign in, **Then** the attempt is rejected with a generic error that does not reveal whether the account exists, no sign-in token is sent, and no session is created.
4. **Given** a customer passed the password step but submits an expired, already-used, tampered, wrong-purpose, or wrong-email token at step 2, **When** they attempt to sign in, **Then** access is denied with a clear message, no session is created, and they can restart sign-in or request a new sign-in token as allowed.
5. **Given** a customer causes multiple sign-in tokens to be issued after successful password verification, **When** a newer token is issued, **Then** only the latest unexpired token grants access and token requests are rate-limited.
6. **Given** a customer wants to retry sign-in from the beginning after a failed token step, **When** they re-enter valid email and password, **Then** a new sign-in token is issued under the same rate limit and any earlier token stops working.

---

### User Story 4 - Recover a forgotten password via an email token (Priority: P2)

As a registered customer who has forgotten my password, I want to request a reset token by email and set a new password so that I can regain access to my account.

**Why this priority**: Account recovery prevents permanent lockout for email-based accounts, but registration and normal sign-in deliver the core MVP value without it.

**Independent Test**: A customer with an email-based account can request a password reset, receive a single-use token by email, set a new password, and sign in with the new password. Requests for unknown emails reveal nothing.

**Acceptance Scenarios**:

1. **Given** a registered customer with email sign-in access, **When** they request a password reset for their email, **Then** a single-use, time-limited reset token is sent to the registered email and a generic confirmation is shown.
2. **Given** a valid, unexpired, unused reset token and a new password that meets the platform's minimum requirements, **When** the customer submits the reset, **Then** the password is updated, the token cannot be reused, all other outstanding email tokens and active sessions for that customer are invalidated, and the customer can sign in with the new password.
3. **Given** an expired, already-used, tampered, or wrong-purpose reset token, **When** the customer submits it, **Then** the reset is rejected with a clear message and they can request a new token.
4. **Given** an unregistered email address, **When** a reset is requested, **Then** the same generic confirmation is shown and no token or account information is disclosed.
5. **Given** an account that only uses Google sign-in, **When** a password reset is requested for its email, **Then** no email password reset is issued and the customer is directed to continue with Google.

---

### User Story 5 - Require authentication before checkout (Priority: P1)

As a visitor, I want to be prompted to register or sign in when I attempt to complete checkout so that I cannot complete a purchase without an authenticated customer account (`US-01.1.1`, `BR-01`, BRD §10.2).

**Why this priority**: This is an explicit acceptance criterion of `US-01.1.1` and a cross-cutting business rule (`BR-01`); it must hold from the first release of authentication.

**Independent Test**: An unauthenticated visitor attempting checkout is blocked and prompted to register or sign in; after successful authentication they are returned to their intended checkout destination.

**Acceptance Scenarios**:

1. **Given** an unauthenticated visitor with items in a cart, **When** they attempt to complete checkout, **Then** checkout is blocked, no order is placed, and they are prompted to register or sign in.
2. **Given** a visitor has authenticated by any supported method, **When** they attempt checkout, **Then** they are allowed to continue into the checkout process.
3. **Given** an unauthenticated request reaches a protected customer action directly, **When** the platform processes it, **Then** the request is rejected server-side and no protected customer data is returned.
4. **Given** an unauthenticated visitor was redirected to sign in from checkout, **When** authentication succeeds, **Then** they are returned to their intended checkout destination.
5. **Given** an authenticated customer has no phone number on their account, **When** they attempt to create an order, **Then** order creation is blocked and they are prompted to add a phone number to their account.

---

### User Story 6 - Maintain and end a secure session (Priority: P2)

As a signed-in customer, I want my session to persist across page refreshes and be ended when I sign out so that my account stays secure and convenient to use.

**Why this priority**: Sessions make authenticated browsing usable across pages and devices, and sign-out/session expiry are required for basic account security (`NFR-05`).

**Independent Test**: After signing in, refreshing or reopening the site keeps the customer signed in while the session is valid; signing out or session expiry blocks further protected access and redirects to sign-in.

**Acceptance Scenarios**:

1. **Given** a signed-in customer with a valid session, **When** they refresh the page or reopen the site before the session expires, **Then** they remain signed in without re-entering credentials.
2. **Given** a customer's session has expired or been revoked, **When** they access a protected customer page or action, **Then** they are prompted to sign in and returned to their intended destination after success.
3. **Given** a signed-in customer, **When** they sign out, **Then** the current session is ended, further protected requests using that session are rejected, and the interface reflects the signed-out state.

---

### Edge Cases

- Two visitors attempt to register the same email at the same time; exactly one account must be created and the other request must follow the duplicate-email path.
- A visitor resubmits registration with the same email as a pending unverified registration; the pending registration's details are updated, earlier verification codes stop working, a fresh code is sent, and no duplicate account exists.
- The same email is submitted with different letter casing or surrounding whitespace; it must be treated as the same address.
- Registration is submitted with missing required fields, malformed email, or a weak password; all submission errors are shown at once with field-level guidance and no account or token is created. Phone number is not part of registration and is validated when the customer adds it to their account.
- A Google account's verified email matches an account created through email registration; Google sign-in must access and link to that account rather than create a duplicate. If the existing account is not yet verified, Google's verified email confirms ownership and the pending account is linked and activated without creating a duplicate (assumption).
- Google sign-in is cancelled, denied, times out, or returns an unverified or missing email; no account or session is created and the customer sees a retryable error.
- Email verification, sign-in, or reset tokens are expired, already used, tampered with, belong to a different email, or were issued for a different purpose; they must be rejected and never grant access.
- A new token is requested while an older token is still valid; the older token must stop working immediately.
- The customer opens the email token on a different browser or device than the one used to start the action; the token must still work while valid and unused (assumption).
- Email delivery fails, is delayed, or the email service is unavailable; the customer must see a clear error with a retry option, no account may become active, and no partial session may exist.
- An email-based customer forgets their password and requests a reset; a Google-only customer cannot set an email password and is directed to Google sign-in.
- An invalid password or unregistered email is submitted at step 1 of email sign-in; the response must be generic and no sign-in token is sent.
- A valid password is submitted but the emailed sign-in token is never delivered; the customer can request a new token (rate-limited) and no session exists until a valid token is entered.
- A customer or attacker makes repeated wrong-password attempts at email sign-in Step 1; after the rate limit is reached, further attempts receive a generic temporary-limit response, no sign-in token is sent, and the customer can retry after the cool-down.
- A customer signs in from multiple browsers or devices; multiple concurrent sessions are allowed by default, and signing out of one ends only that session (assumption).
- A customer's password is reset while they have active sessions; all active sessions for that customer are ended.
- An unauthenticated visitor navigates directly to a protected customer URL or calls a protected action instead of using the UI; the server must reject the request.
- A session expires while the customer is on a page or submitting a form; the next protected action requires sign-in and returns the customer to the intended destination.
- A customer attempts to register an email that belongs to an existing Google-only account; no duplicate account is created and the customer is guided to Google sign-in.
- A visitor signs in with Google and later tries to use "forgot password" for that email; no password is created and the customer is guided to Google sign-in.

## Requirements *(mandatory)*

### Functional Requirements

Each requirement traces to a PRD story, BRD rule, or is explicitly marked **[Assumption]**.

#### Registration and email verification

- **FR-001**: The system MUST let a visitor register an individual customer account by submitting required fields: full name, email address, and password (`US-01.1.1`; user-confirmed 2026-12-23). All three fields are required. Email must pass standard format validation, and the password must meet the platform's minimum password requirements (default: at least 8 characters) **[Assumption]** (`NFR-05`). Phone number MUST NOT be collected at registration (user-confirmed 2026-12-23); see FR-029.
- **FR-002**: Email-based registration MUST require proof of email ownership through a single-use token sent to the submitted email address before the account becomes active (`US-01.1.1`; user-confirmed identity verification).
- **FR-003**: On successful token confirmation, the system MUST create an active customer account and sign the visitor in as that customer **[Assumption: automatic sign-in after successful verification]** (`US-01.1.1`).
- **FR-004**: The system MUST normalize emails (trimmed, case-insensitive) and enforce that each email maps to at most one customer account. A duplicate registration attempt for an existing active account, including concurrent ones, MUST NOT create or modify a second account; the visitor is directed to sign in or recover access (`US-01.1.1`). For an existing pending unverified registration, resubmitting registration MUST update that single pending registration's full name and password (never create a second account), invalidate earlier verification codes, send a fresh verification code, and keep the account inactive until verified (user-confirmed 2026-12-23).
- **FR-005**: Email verification tokens MUST be 6-digit numeric codes entered in the application, single-use, bound to the target email and purpose, time-limited (default 10 minutes), attempt-limited (default 5 failed verification attempts per token) **[Assumption]**, and superseded when a newer token is issued for the same email and purpose. Token requests MUST be rate-limited (default 3 per 15 minutes per email) **[Assumption]** (`NFR-05`).
- **FR-006**: If email delivery fails, the system MUST show a clear failure state with a retry option, MUST NOT activate the account or create a session, and MUST allow the pending registration to continue with a new token **[Assumption]** (`US-01.1.1`).
- **FR-007**: Verifying a token MUST NOT depend on the same browser or device that started the action; any valid, unexpired, unused token for the matching email and purpose is accepted **[Assumption]**.

#### Email sign-in

- **FR-008**: Email sign-in MUST be a two-step process (`US-01.1.2`; user-confirmed 2026-12-23). **Step 1:** the customer submits email and password; only valid credentials advance to token issuance. **Step 2:** the customer enters the 6-digit numeric, single-use, unexpired sign-in token sent to the registered email. Access MUST NOT be granted until both steps succeed.
- **FR-009**: In Step 1, invalid email/password credentials — including an unregistered email — MUST NOT issue a sign-in token, MUST NOT create a session, and MUST return a generic error that does not reveal whether the account exists (`US-01.1.2`; `NFR-05`). In Step 2, a valid token combined with a passed password step grants access; an invalid, expired, reused, tampered, wrong-purpose, or wrong-email token MUST NOT grant access and MUST return a clear error.
- **FR-010**: Sign-in tokens MUST be 6-digit numeric codes entered in the application, single-use, time-limited (default 10 minutes), attempt-limited (default 5 failed verification attempts per token) **[Assumption]**, valid only for the sign-in purpose, tied to the email that passed Step 1, and invalidated when a newer token is issued, when the attempt limit is exceeded, or when sign-in succeeds. Issuing a new sign-in token requires re-passing Step 1 and is rate-limited (default 3 per 15 minutes per email) **[Assumption]** (`NFR-05`).
- **FR-011**: The Step 1 error for an unregistered email MUST be indistinguishable from the error for a wrong password, and no token or account information may be sent for an unknown email **[Assumption]** (`NFR-05`).
- **FR-030**: Repeated failed email sign-in Step 1 attempts MUST be rate-limited per email and per IP with a temporary cool-down (default 5 failed attempts per 15 minutes per email and per IP) **[Assumption]** and MUST return a generic response that does not reveal whether the account exists; no sign-in token is issued while limited, and the email failure counter resets after successful sign-in or expiry of the window (user-confirmed 2026-12-23; `NFR-05`).

#### Google sign-in

- **FR-012**: The system MUST offer "Continue with Google" as a registration and sign-in option for customers, and Google sign-in MUST NOT require an emailed token (user direction; `US-01.1.1`, `US-01.1.2`).
- **FR-013**: A first successful Google sign-in with a verified Google email that matches no customer account MUST automatically create an active individual customer account using the verified Google email and basic profile information, and sign the customer in **[Assumption]** (`US-01.1.1`).
- **FR-014**: A returning Google customer MUST be signed in to the same account. If the verified Google email already matches an existing customer account, Google sign-in MUST sign in to that existing account and link the Google identity to it, without creating a duplicate **[Assumption]** (`US-01.1.1`; `NFR-05`).
- **FR-015**: Cancelled, denied, failed, or incomplete Google authentication MUST NOT create an account or session; the customer MUST see a clear retryable error. A Google account without a verified email address MUST be refused **[Assumption]** (`NFR-05`).
- **FR-016**: Google sign-in MUST grant customer access only and MUST NOT grant administrative or employee access (`NFR-06`; Epic 02 scope boundary).
- **FR-017**: Accounts that use only Google sign-in MUST NOT be able to set an email password through the password-reset flow; the customer is directed to continue with Google **[Assumption]** (`NFR-05`).

#### Password recovery

- **FR-018**: A registered customer with email sign-in access MUST be able to request a password reset. The system MUST send a 6-digit numeric, single-use, time-limited, attempt-limited reset code to the registered email and show a generic confirmation for every request, whether or not an account exists (user direction; `US-01.1.2`; `NFR-05`).
- **FR-019**: A valid, unexpired, unused reset token MUST let the customer set a new password that meets the platform's minimum password requirements. On success, the token is consumed, all other outstanding email tokens and all active sessions for that customer are invalidated, and the customer can sign in with the new password **[Assumption]** (`NFR-05`).
- **FR-020**: Expired, already-used, tampered, wrong-purpose, or wrong-email reset tokens MUST be rejected without changing the password, and the customer MUST be able to request a new token. A new reset request MUST invalidate the previous reset token **[Assumption]** (`NFR-05`).

#### Sessions and access control

- **FR-021**: Successful authentication MUST establish a customer session that persists across page refreshes and is renewed without re-prompting the customer while the session remains valid (`NFR-05`; user direction; clarified 2026-12-23). The access credential MUST expire after 15 minutes; the refresh credential MUST expire after 30 days of inactivity (rolling window extended on successful refresh), MUST be rotated on each renewal, and MUST be rejected if a previously rotated refresh credential is reused.
- **FR-022**: When a session expires or is revoked, further protected customer access MUST be refused, the customer MUST be prompted to sign in, and after successful authentication they MUST be returned to their intended destination **[Assumption]** (`NFR-05`).
- **FR-023**: Signing out MUST end the current session and prevent its further use; the interface MUST reflect the signed-out state (`NFR-05`).
- **FR-024**: Authentication MUST be enforced server-side. Requests to protected customer actions without a valid session MUST be rejected regardless of what the client interface shows (`BR-01`; `NFR-06`).
- **FR-025**: Guests MAY browse and use the cart, but completing checkout or any purchase MUST require an authenticated customer session; unauthenticated checkout attempts MUST be blocked (`US-01.1.1`; `BR-01`; BRD §10.2; user-confirmed 2026-12-23).
- **FR-026**: Session credentials MUST be transported only over secure connections and MUST NOT be accessible to browser page scripts; token values MUST NOT appear in visible responses or logs (`NFR-05`; user direction).
- **FR-027**: Authentication screens, validation and error messages, and authentication emails MUST be available in English and Arabic with correct `ltr`/`rtl` direction, and authentication screens MUST work on mobile, tablet, and desktop (`NFR-02`, `NFR-03`; `US-19.1.1`, `US-19.2.1`).
- **FR-028**: Security-relevant authentication events — registration and verification outcomes, sign-in Step 1 and Step 2 outcomes, token issuance and use, password resets, session renewal failures, and sign-out — MUST be recorded with timestamp, outcome, and account reference when known, without recording passwords or token values **[Assumption]** (`NFR-05`, `NFR-09`).
- **FR-029**: Phone number MUST NOT be collected during registration; a customer MUST add a phone number to their account (format-validated, not unique, not verified by SMS) before creating an order, and order creation MUST be blocked until a valid phone number exists on the account (`US-01.1.1`; BRD §10.2; user-confirmed 2026-12-23).

### Key Entities *(include if feature involves data)*

- **Customer Account**: A customer identity with a unique normalized email, full name, optional phone number (not collected at registration; required before order creation), password credential and/or linked Google identity, verification and active status, creation timestamp, and last sign-in timestamp. This feature covers individual customer accounts only; business profile and approval data belong to Epic 14.
- **Email Action Token**: A 6-digit numeric, single-use, time-limited, attempt-limited proof sent to a customer's email for exactly one purpose — registration email verification, Step 2 of email sign-in, or password reset — and entered in the application. Tracks the target email, purpose, issuance time, expiry time, failed attempt count, and status (pending, used, expired, superseded, locked). Sign-in tokens are issued only after a successful password check. The code itself is never disclosed by the system after delivery.
- **External Identity Link**: An association between a Customer Account and a verified Google account identity. Each Google identity links to exactly one Customer Account; one Customer Account may have at most one Google link and an optional email password credential.
- **Customer Session**: An authenticated state for a customer with a 15-minute access credential and a 30-day rolling refresh credential (rotated on renewal), plus issue time, expiry/renewal state, and revocation status. A customer may have multiple concurrent sessions; ending or revoking a session prevents further protected access through it.
- **Authentication Event**: A security/traceability record of an authentication-related action with event type, timestamp, outcome, and account reference when known. Passwords and token values are never stored in this record.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: At least 95% of visitors who receive a registration token complete registration within 2 minutes of receiving it.
- **SC-002**: 100% of expired, invalid, reused, wrong-purpose, or wrong-email tokens are rejected and grant no account access; at least 99% of valid, unexpired, unused tokens are accepted on the first attempt.
- **SC-003**: 100% of unauthenticated checkout attempts are blocked and routed to register or sign in, with zero orders created.
- **SC-004**: A customer already signed in to Google can complete Google sign-in from the sign-in page in no more than 3 interactions and without receiving or entering any email token.
- **SC-005**: At least 90% of customers with an eligible account who request a password reset complete setting a new password within 5 minutes of receiving the reset email.
- **SC-006**: At least 95% of requested authentication emails are delivered within 2 minutes under normal operation; when delivery fails, 100% of affected customers see a retry path and no account becomes active.
- **SC-007**: Zero duplicate customer accounts exist for the same verified email across email registration, email sign-in, and Google sign-in paths.
- **SC-008**: 100% of authentication screens and their primary flows pass functional and visual review in English and Arabic (`rtl`/`ltr`) on mobile, tablet, and desktop viewports, with no missing translation strings.
- **SC-009**: After sign-out or password reset, 0 previously issued sessions for the affected customer remain usable.
- **SC-010**: 100% of email sign-in attempts with an invalid email or password stop at Step 1, with zero sign-in tokens sent and zero sessions created.
- **SC-011**: 100% of order-creation attempts by authenticated customers without a phone number on their account are blocked until a valid phone number is added.
- **SC-012**: 100% of Step 1 attempts beyond the failed-password rate limit during the cool-down are rejected with zero sign-in tokens sent and without revealing whether the email exists.

## Assumptions

- **Scope boundary**: This feature covers individual customer registration, two-step email sign-in, Google sign-in, password recovery, session handling, and the authentication gate for checkout. Business account registration and approval (`US-14.1.1`, `US-14.1.2`), profile/address management (Feature 1.2), and employee/admin account management (Epic 02) are out of scope.
- **User-confirmed technical direction (for the planning phase, not additional product requirements)**: email action tokens are generated and verified using the Microsoft Identity account stack and delivered by the configured mail service; Google is the only external social sign-in provider; the authenticated session uses backend-issued JWT access and refresh tokens carried in browser cookies read by the backend, matching the task-managments reference project. "Microsoft identity" is interpreted as the Microsoft Identity account infrastructure, not a Microsoft-account social login.
- **User-confirmed product decisions (2026-12-23)**: registration requires full name, email, and password; phone number is removed from the sign-up form and must be added to the account before creating an order; email ownership is verified with a 6-digit emailed code at registration; resubmitting registration for a pending unverified email updates the pending details and sends a fresh code; email sign-in is two-step — valid email and password first, then a single-use emailed 6-digit code second; password recovery uses an emailed 6-digit reset code; Google sign-in is the only flow that bypasses emailed codes. These resolve PRD §14's *exact registration fields and identity-verification process* for this feature. No other PRD §14 item is treated as approved.
- **Default security and UX parameters** (reasonable product defaults, not BRD-mandated numbers; carried into planning unless revised): email action tokens are 6-digit numeric codes entered in the application and expire after 10 minutes; a token is invalidated after 5 failed verification attempts; token requests are limited to 3 per 15 minutes per email; failed email sign-in Step 1 attempts are limited to 5 per 15 minutes per email and per IP with a temporary cool-down and generic responses; tokens work across browsers/devices; successful registration verification signs the visitor in automatically; first Google sign-in creates an account automatically; accounts are linked by verified email; Google-only accounts cannot perform an email password reset; password reset invalidates all active sessions; password minimum is 8 characters; standard email format validation applies at registration; phone number is not collected at registration and is format-validated when added to the account before order creation; access credentials expire after 15 minutes; the refresh window is 30 days rolling and refresh credentials rotate on use; multiple concurrent sessions per customer are allowed and signing out ends only the current session; security-relevant authentication events are logged without secrets.
- **Email and identity dependencies**: Transactional email delivery and Google sign-in credentials must be configured in each environment. Prototype and failure-state handling must cover email-service and Google-provider failures.
- **Protected-route dependency**: Checkout and other customer-only features delivered in later epics must enforce the authentication guard and phone-number requirement defined here. This feature provides the authentication gate, session contract, and order-creation phone guard; adding a phone number to the account UI belongs to Feature 1.2 (profile) and full checkout/order behavior belongs to Epic 06.
- **Localization and responsiveness**: Per `NFR-02` and `NFR-03`, all authentication screens must support English and Arabic with RTL/LTR and desktop, tablet, and mobile layouts. No numeric accessibility, availability, or performance target is specified in the BRD; the time-based success criteria above are product defaults to confirm.
- **Prototype gate**: Customer-facing authentication UI requires an accepted standalone prototype at `Frontend/Prototypes/customer-registration-sign-in.html` before any application code is written (Constitution Principle II). The prototype must show the real flow plus mobile/tablet/desktop, `en`/`ar` RTL, loading, empty, error, and permission-restricted states.
- **Requirements status**: BRD v3.0 and PRD v1.0 are pending client approval; this specification is a draft and must not be treated as baselined until those approvals are resolved. All clarifications raised in this specification have been resolved by the user on 2026-12-23.
