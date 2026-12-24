# Contract: Authentication REST API

**Feature**: `001-customer-registration-sign-in` | **Date**: 2026-12-23

Base path: `/api/v1` (API versioning). Content type `application/json; charset=utf-8`.
All endpoints are under `AuthController` (`Api/Controllers/v1/AuthController.cs`) unless noted.
Handlers return `ErrorOr<T>`; failures map to RFC 7807 Problem Details via
`ToProblemDetailsObjectResult()`. Validation failures include an `errors` object (field → messages).
Rate limits are enforced server-side; the client mirrors them with localized messages.

## Common conventions

### Cookies (set on successful authentication and refresh)

| Cookie | Value | Attributes |
|---|---|---|
| `heg_access` | Signed JWT access token (`sub`, `sid`, `jti`, `typ=access`, `amr`, `iat`, `exp`) | `HttpOnly`, `Secure`, `SameSite=Lax`, `Path=/`, `Max-Age=900` (15 min) |
| `heg_refresh` | Opaque random refresh token (256-bit) | `HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/api/v1/auth`, `Max-Age=2592000` (30 days, renewed on rotation) |

- Tokens are never returned in JSON response bodies or logs (`FR-026`).
- Cookies are cleared (`Max-Age=0`) on sign-out and on a failed/reused refresh.
- All unsafe methods (`POST`, `PUT`, `PATCH`, `DELETE`) validate the `Origin` header against the
  configured allowed frontend origin; mismatch → `403` Problem Details (`code: "csrf_origin_mismatch"`).

### Error shape (RFC 7807)

```json
{
  "type": "https://.../problems/invalid-credentials",
  "title": "Invalid email or password",
  "status": 401,
  "detail": "The email or password is incorrect.",
  "instance": "/api/v1/auth/sign-in/email",
  "code": "invalid_credentials",
  "errors": { "email": ["..."] }
}
```

`errors` is present only for validation failures. `code` is a stable machine-readable string used
by the frontend to localize messages; `detail` is safe for end users and never reveals whether an
email exists where the spec requires indistinguishability.

### Common status codes

| Status | Meaning |
|---|---|
| `200` / `202` | Success / accepted (verification or email dispatch) |
| `204` | Success, no body (sign-out) |
| `302` | Browser redirect (Google auth handler/start/callback endpoints) |
| `400` | Validation failure or invalid/expired/locked code |
| `401` | Invalid credentials, missing/expired session, failed refresh |
| `403` | Origin check failed (CSRF) or authenticated account not eligible |
| `404` | Not used for auth lookups (avoid account enumeration) |
| `409` | Duplicate active email on registration |
| `429` | Rate limit exceeded; includes `Retry-After` header (seconds) |
| `500` | Email delivery failure (`code: "email_delivery_failed"`, retryable) or unexpected error |

### Default limits and expiry values (configurable, spec defaults)

| Setting | Default |
|---|---|
| Action code length | 6 digits, numeric |
| Action code expiry | 10 minutes |
| Failed attempts per token | 5 (token becomes locked) |
| Token issuance limit | 3 per 15 minutes per email + `OtpType` |
| Sign-in Step 1 failed attempts | 5 per 15 minutes per email and per IP |
| Password length | 8–128 characters |
| Access token lifetime | 15 minutes |
| Refresh window | 30 days rolling, rotated on each refresh |

---

## Endpoints

### 1. `POST /auth/register`

Create a pending customer registration and send a registration verification code.
Body: `{ "fullName": string, "email": string, "password": string }`.

| Case | Status | Body / Effect |
|---|---|---|
| Valid new email | `202` | `{ "status": "verification_sent", "email": "<normalized>", "expiresInSeconds": 600 }`; pending `User` created (`Role = UserRole.Customer`, `EmailConfirmed = false`); 6-digit code emailed; audit events recorded |
| Valid email matching a `PendingVerification` account | `202` | Same response; pending full name/password updated, all earlier codes superseded, fresh code emailed (`FR-004`, `US-01.1.1` #8) |
| Email belongs to an active account | `409` | Problem `code: "email_in_use"`, `title: "Email already registered"`; no account modified; response directs to sign-in/recovery; audit recorded (`FR-004`) |
| Invalid fields | `400` | Problem with `code: "validation_failed"` and `errors` for `fullName`, `email`, `password`; no account/token created |
| Token request limit exceeded | `429` | Problem `code: "rate_limited"`, `Retry-After`; no new code |
| Email delivery fails | `500` | Problem `code: "email_delivery_failed"`; issued token voided; account stays pending/inactive; no session/cookies (`FR-006`) |

Phone number is not accepted or collected. A phone field in the request is ignored/rejected by the
validator as an unknown field per API validation conventions (not part of the contract).

### 2. `POST /auth/register/verify`

Confirm the registration email with the 6-digit code; activates the account and signs the customer
in.
Body: `{ "email": string, "code": string }` (`code` exactly 6 digits).
Success `200`:

```json
{
  "user": {
    "id": "guid",
    "fullName": "string",
    "email": "normalized@example.com",
    "role": "Customer",
    "phoneNumber": null,
    "hasPhoneNumber": false,
    "authMethods": ["email"],
    "createdAt": "2026-12-23T00:00:00Z"
  }
}
```

`role` is always `"Customer"` in this feature (registration creates `User.Role = Customer`; clients
never supply a role).

Sets `heg_access` and `heg_refresh` cookies. Consumes the token, activates the account, creates a
session, updates `LastSignInAt`, records audit events.

| Failure | Status | `code` |
|---|---|---|
| Malformed email/code | `400` | `validation_failed` + `errors` |
| No matching pending OTP / wrong email / wrong `OtpType` | `400` | `code_invalid` |
| Code expired | `400` | `code_expired` |
| Code already used or superseded | `400` | `code_invalid` (clear message to request a new code) |
| Too many failed attempts on this code | `400` | `code_locked` (detail explains a new code is required; no session/activation; visitor can request a new code) |

The contract maps locked tokens to `400` with `code: "code_locked"`; no session or activation occurs.
Final status mapping is centralized in the Problem Details mapper and covered by handler tests.

### 3. `POST /auth/register/resend`

Request a fresh registration verification code.
Body: `{ "email": string }`.
- `202` `{ "status": "verification_sent", "expiresInSeconds": 600 }` for both existing pending and
  unknown emails (generic; no account enumeration for resend). For an existing pending account,
  earlier codes are superseded and a new code is emailed.
- `429` `rate_limited` with `Retry-After` when the per-email + `OtpType` issuance limit is hit.
- `500` `email_delivery_failed` if SMTP delivery fails for an existing pending account; voided token.

### 4. `POST /auth/sign-in/email` (Step 1)

Verify email + password. Body: `{ "email": string, "password": string }`.

| Case | Status | Body / Effect |
|---|---|---|
| Valid credentials for an active email-capable account | `202` | `{ "status": "token_sent", "expiresInSeconds": 600 }`; single-use sign-in code emailed; no session/cookies yet; earlier sign-in codes superseded (`FR-008`, `FR-010`) |
| Unregistered email, wrong password, inactive/pending account, or Google-only account (no password) | `401` | Generic Problem `code: "invalid_credentials"`, same title/detail for all cases; no token sent; no session (`FR-009`, `FR-011`) |
| Invalid input format | `400` | `validation_failed` with `errors` |
| Failed-attempt rate limit exceeded (per email or per IP) | `429` | Generic Problem `code: "rate_limited"`, `Retry-After`; no token sent; message does not reveal whether email exists (`FR-030`, `SC-012`) |
| Email delivery fails for valid credentials | `500` | `email_delivery_failed`; token voided; no session; customer can retry Step 1 |

Successful Step 1 resets the per-email failed-attempt counter (per-IP counter expires naturally).

### 5. `POST /auth/sign-in/email/verify` (Step 2)

Submit the emailed sign-in code. Body: `{ "email": string, "code": string }`.
Success `200`: same `{ "user": {...} }` shape as registration verify; sets session cookies;
consumes the `EmailSignIn` token; creates session; records audit.

Failures: same code error contract as `POST /auth/register/verify` (`validation_failed`,
`code_invalid`, `code_expired`, `code_locked`). Wrong email, wrong `OtpType`, expired, reused,
tampered, or locked codes never grant access or create a session. The customer may restart at
Step 1; a new Step 1 success supersedes any earlier sign-in code.

### 6. `POST /auth/password/forgot`

Request a password reset code. Body: `{ "email": string }`.
- Always `202` `{ "status": "reset_requested" }` for any syntactically valid email
  (registered, unregistered, or Google-only) to avoid account enumeration (`FR-018`, `US-01.1.2`).
- For an active email-capable account: issue/supersede `ResetPassword` code and email it.
- For a Google-only active account: no reset code; send an informational email telling the customer
  to continue with Google (`FR-017`).
- For unknown/pending email: no email, no token.
- `429` `rate_limited` with `Retry-After` when the per-email + `OtpType` issuance limit is exceeded
  (generic).
- Delivery failure is logged/audited; response stays `202` generic (retry path is repeating the
  request within the limit).

### 7. `POST /auth/password/reset`

Set a new password using the emailed reset code.
Body: `{ "email": string, "code": string, "newPassword": string }`.
Success `200` `{ "status": "password_reset" }`:
- updates password hash via `UserManager` (`RemovePasswordAsync` then `AddPasswordAsync`; only
  active email-capable accounts receive reset codes), consumes the reset token;
- invalidates all other outstanding OTPs for the account (`Superseded`) and removes their Redis cache entries;
- revokes all active sessions and refresh tokens for the account;
- does **not** create a session; the customer signs in with the new password;
- records audit events.

Failures: `400 validation_failed` (including password policy failure with `errors.newPassword`),
`code_invalid`, `code_expired`, `code_locked`. No password change or session creation on failure.

### 8. Google sign-in with `Microsoft.AspNetCore.Authentication.Google`

Flow (user-confirmed 2026-12-23; no custom OIDC/PKCE client in application code):
- Google OAuth handler configuration: `CallbackPath = /api/v1/auth/google/signin-google` (the URI
  registered in the Google OAuth web client), `SignInScheme = "External"` (temporary Identity
  external cookie scheme), scopes `openid email profile`, and `OnRemoteFailure`/`OnAccessDenied`
  handlers that redirect to `{frontend}/sign-in?authError=google_cancelled|google_failed` after
  clearing the external cookie. No session/account change occurs.
- **`GET /auth/google/start`** — browser navigation. Validates `returnUrl` is a local relative
  path beginning with `/` (otherwise `/`), then returns a challenge (`302` to Google) via
  `Challenge(GoogleDefaults.AuthenticationScheme, props)` with
  `RedirectUri = /api/v1/auth/google/signin-callback`. The handler generates and validates OAuth
  state/correlation itself. Audit `GoogleSignInStarted`.
- **`GET /auth/google/signin-google`** — internal OAuth handler callback path; ASP.NET Core
  `Microsoft.AspNetCore.Authentication.Google` processes Google's response, validates the handler
  correlation/nonce, writes the external principal (claims `sub`, `email`, `email_verified`) into
  the External cookie scheme, and redirects to `/api/v1/auth/google/signin-callback`.
- **`GET /auth/google/signin-callback`** — app callback action. Reads the External scheme
  principal (`AuthenticateAsync("External")`) and deletes the external cookie. On missing/failed
  principal → redirect `{frontend}/sign-in?authError=google_failed`; no session.
  - Requires `email_verified` true and non-empty email; otherwise redirect
    `{frontend}/sign-in?authError=google_unverified_email`, no account/session (`FR-015`).
  - Sends `SignInWithGoogle` command; it resolves via `UserManager` (only `Role == Customer` users
    may sign in through this customer flow; a matched `Employee`/`Admin` user fails without linking
    or session):
    - `FindByLoginAsync("Google", sub)` → existing linked customer signs in;
    - else `FindByEmailAsync(normalizedEmail)` → link via `AddLoginAsync` (reject if this user
      already has another Google login or `Role != Customer`), activate pending registration
      (`EmailConfirmed = true`, verified email proves ownership), sign in (`FR-013`, `FR-014`);
    - else create active individual `User` with `CreateAsync(new User { ..., Role =
      UserRole.Customer }, password: null)` (Google-only, no password), `AddLoginAsync`, sign in.
  - Success sets `heg_access`/`heg_refresh` cookies and `302` redirects to the validated local
    `returnUrl` (default `/account`).
  - Audit events: `GoogleSignInStarted`, `SignInWithGoogleSucceeded`/`SignInWithGoogleFailed`,
    `GoogleLoginLinked`, `GoogleAccountActivated`. Google access/refresh tokens are not persisted or
    returned.

### 10. `POST /auth/refresh`

Use case: `RefreshToken`. Reads `heg_refresh` cookie. No request body.
- Valid active session/token → rotates refresh token, extends session expiry to now + 30 days, sets
  new `heg_access` and `heg_refresh` cookies, returns `200` `{ "user": {...} }` (same shape as
  `/auth/me`).
- Missing/invalid/expired/revoked token → `401` Problem `code: "session_invalid"`, clears both
  cookies.
- Already-rotated token (reuse) → revokes the entire session, audits
  `RefreshTokenReuseDetected`, returns `401` `code: "session_invalid"`, clears cookies.
- Concurrent refresh on the same token: at most one succeeds; the other receives `401` or is
  handled by the client single-flight queue (no two live refresh tokens are minted).

### 11. `POST /auth/sign-out`

Use case: `SignOut` (shared sign-out for the whole system).
Requires a valid session (access JWT or refresh cookie identifying the session). Revokes only the
current session (`sid`) and its refresh tokens; clears both cookies; returns `204`. If already
signed out/invalid cookie, still clears cookies and returns `204` (idempotent). Audits `SignedOut` /
`SessionRevoked`.

### 12. `GET /auth/me`

Query: `GetCurrentUser` (the shared current-user query used across the system).
Requires `CustomerOnly` policy (valid active session, active `User` with `Role = Customer`). Returns
`200` user object:

```json
{
  "id": "guid",
  "fullName": "string",
  "email": "normalized@example.com",
  "role": "Customer",
  "phoneNumber": null,
  "hasPhoneNumber": false,
  "authMethods": ["email", "google"],
  "createdAt": "2026-12-23T00:00:00Z"
}
```

`GetCurrentUser` is the shared current-user query for the whole system (returns the full `User`
role field); customer features consume this customer-only policy variant. `authMethods` contains
`"email"` when `PasswordHash != null` and `"google"` when a Google login exists in Identity
(`AspNetUserLogins`). `401` with `code: "session_invalid"` (or `"unauthenticated"`) when
missing/expired/revoked. Never exposes password hash or tokens.

### 13. `GET /auth/checkout-eligibility`

Requires `CustomerOnly` policy. Returns `200`:

```json
{ "canCheckout": false, "reason": "phone_required" }
```

or `{ "canCheckout": true, "reason": null }`. `401` when unauthenticated. Backed by
`ICheckoutEligibilityGuard` (active account + present valid phone); future Epic 06 order-creation
endpoints MUST call the same guard server-side (`BR-01`, `FR-025`, `FR-029`, `SC-011`).

---

## Authorization policies

| Policy | Requirement | Applies to |
|---|---|---|
| `CustomerOnly` | Valid `heg_access` JWT (signature, issuer, audience, expiry), `typ=access`, active `sid` session (not revoked/expired), `User.EmailConfirmed = true`, and `User.Role == UserRole.Customer` (2) | `/auth/me`, `/auth/checkout-eligibility`, and all future customer-only endpoints (non-customer authenticated users receive `403`) |
| `CheckoutEligible` (guard, not a blanket policy) | `CustomerOnly` + `ICheckoutEligibilityGuard` succeeds (phone present & valid) | Future order-creation endpoints; exposed as a query now for UX |

Employees/admins are out of scope for this feature; a customer session never grants employee/admin
permissions (`FR-016`, `NFR-06`).

---

## Contract tests / verification mapping

| Contract area | Backend unit tests (`Application.UnitTests.Authentication`) |
|---|---|
| Registration validation/normalization/duplicate/pending update | `RegisterCustomerTests`, `RegisterCustomerValidatorTests` |
| Verification/OTP lifecycle (type enum, expiry, lock, reuse, supersession, cross-type/email) | `VerifyRegistrationEmailTests`, `OtpTests` |
| OTP Redis cache (key/TTL/metadata only/miss fallback/invalidation/error fallback) | `OtpCacheTests`, `RedisCachingTests` |
| Delivery failure handling | `RegisterCustomerTests` / `ResendRegistrationVerificationTests` with mocked `IEmailSender` |
| Step 1 generic errors and rate limits | `SignInEmailStep1Tests`, `RateLimiterTests` |
| Step 2 token-only access | `VerifyEmailSignInTokenTests` |
| Google creation/link/activation/refusal/cancel | `SignInWithGoogleTests` (with mocked `UserManager` / `IUserStore`), `GoogleAuthEndpointTests` (thin controller) |
| Reset request generic response, Google-only info email, reset invalidations | `RequestPasswordResetTests`, `ResetPasswordTests` |
| Session creation/rotation/sliding expiry/reuse/logout/password-reset revocation | `RefreshTokenTests`, `SignOutTests`, `SessionTests` |
| Me + checkout/phone guard | `GetCurrentUserTests`, `GetCheckoutEligibilityTests`, `CheckoutEligibilityGuardTests` |
| Audit events without secrets | handler tests assert `IAuthenticationAuditService` calls and absence of code/password/token values |
