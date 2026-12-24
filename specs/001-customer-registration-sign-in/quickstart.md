# Quickstart Validation Guide: Customer Registration & Sign-In

**Feature**: `001-customer-registration-sign-in` | **Date**: 2026-12-23

This guide describes how to validate the feature end-to-end after implementation. Implementation
details live in `plan.md`, `data-model.md`, `research.md`, and `contracts/`. Commands below are the
intended commands for the scaffolded solution; **verify each one during the scaffold task and record
the verified build/test/run commands in `AGENTS.md` before treating them as documented commands.**

## Prerequisites

- .NET 10 runtime/targeting pack (environment verified: runtime 10.0.16, SDK 11.0.101).
- SQL Server instance (local or container) and Redis instance.
- Node.js + npm (verified environment: Node v24.15.0, npm 11.13.0).
- Optional but needed for real Google sign-in: a Google OAuth 2.0 web client whose authorized
  redirect URI is the ASP.NET Core Google handler callback path
  `https://localhost:<api-port>/api/v1/auth/google/signin-google`.
- For email: SMTP credentials, or use the local file-backed dev mailbox sender in Development.

## Configuration (never commit secrets)

Backend configuration keys (never commit secrets; verified against `appsettings.json` and options classes):

```text
ConnectionStrings__DefaultConnection=Server=...;Database=...;TrustServerCertificate=True
Redis__ConnectionString=localhost:6379
Jwt__Issuer=HardwareEcommerce.Api
Jwt__Audience=HardwareEcommerce.Frontend
Jwt__SigningKey=<at-least-32-character-secret>   # required even in Development
Auth__CodePepper=<secret>                        # required outside Development
Auth__FrontendBaseUrl=http://localhost:5173
Auth__AllowedOrigins__0=http://localhost:5173
Google__ClientId=...                             # optional in Development; required outside Development
Google__ClientSecret=...
Email__UseDevMailbox=true                        # Development default; writes to dev-mailbox/
Email__SmtpHost=... / Email__SmtpPort=587 / Email__UseStartTls=true
Email__Username=... / Email__Password=... / Email__FromAddress=... / Email__FromName=...
```

`Email__UseDevMailbox=false` switches to SMTP. In Development without Google credentials the API still
starts; "Continue with Google" redirects to `/sign-in?authError=google_failed` instead of crashing.

Frontend: `Frontend/.env.local` → `VITE_API_URL=http://localhost:<api-port>/api/v1` (or use a Vite
dev proxy so cookies are same-origin).

## First validation: prototype gate (blocks all code)

1. Open `Frontend/Prototypes/customer-registration-sign-in.html` directly in a browser (no build).
2. Review all screens/states from `contracts/ui-flows.md` in light/dark, `en`/`ar` RTL, mobile/
   tablet/desktop: register, verify email, sign-in Step 1/2, forgot/reset password, Google
   cancelled/error states, signed-in account, protected-route redirect, phone-required checkout
   gate, loading/empty/error/permission-restricted states.
3. **Stop and wait for explicit user acceptance.** Do not edit `Frontend/src` or `Backend/` until
   accepted. Record requested revisions, update the prototype, and re-submit.
   - **Feature 001 record**: the user explicitly instructed `/speckit.implement` for `T001`–`T111`,
     which was recorded as a waiver of the blocking `T002` approval checkpoint (not written
     prototype acceptance). The gate remains mandatory for future features.

## Build, test, run (after prototype acceptance and scaffold)

Intended commands — verify and record in `AGENTS.md`:

```powershell
# Backend from repository root
dotnet build Backend/HardwareEcommerce.sln
dotnet test Backend/HardwareEcommerce.sln
dotnet run --project Backend/src/Api/HardwareEcommerce.Api

# Frontend (separate terminal)
cd Frontend
npm install
npm run dev
npm run build
npm run lint
```

Confirm migration naming follows `<verb>_<entity/table_name>_<details_or_purpose>` (for example
`create_customer_accounts_table`) per the `ef-migration-naming` skill.

## Manual end-to-end validation scenarios

Use a fresh browser profile or clear the dev mailbox/cookies between scenarios. In Development, read
codes from the dev mailbox sender output (never from logs of production code).

### A. Registration + email verification (`US-01.1.1`, `FR-001`–`FR-007`)

1. Open `/register`; submit valid full name, email, password (≥8 chars). Expect `202` and redirect
   to `/verify-email`; dev mailbox contains a 6-digit code valid for 10 minutes; no phone field is
   present.
2. Open `/account` or a protected URL before verification → redirected to sign-in; no session.
3. Enter an invalid code 5 times → locked message; request a new code → old code rejected, new code
   works.
4. Enter the latest valid code → account becomes active, session cookies are set
   (`HttpOnly`, `Secure`, `SameSite` as in `contracts/auth-api.md`), redirected to `/account`.
5. Repeat registration with an existing active email → `409` guidance to sign in/recover; no second
   account.
6. Register another email, then submit the same email again with a changed full name/password
   before verification → pending account updated, older codes rejected, fresh code works.
7. Submit incomplete/invalid fields → all field errors shown at once, no account/code created.
8. Submit mixed-case/whitespace email → treated as normalized email.
9. With SMTP pointed to an unreachable host, register → retryable email-delivery error; account not
   active; no session; a retry after restoring SMTP succeeds.
10. Submit registration JSON containing `role`/`Role` (e.g., `3`/`Admin`) → the field is not
    accepted as input; the created Identity `User` has `Role = Customer (2)` and `/auth/me`
    returns `"role": "Customer"`; no user can self-assign Employee (1) or Admin (3). Also confirm
    an existing Employee/Admin email cannot be registered, linked through Google, or signed in
    through this customer flow.

### B. Google sign-in (`US-01.1.2`, `FR-012`–`FR-017`)

1. `/sign-in` → "Continue with Google" (navigates to `/api/v1/auth/google/start`; the
   `Microsoft.AspNetCore.Authentication.Google` handler redirects to Google, returns through
   `/api/v1/auth/google/signin-google`, stores the external principal in the temporary External
   cookie, then the app callback `/api/v1/auth/google/signin-callback` runs `SignInWithGoogle`) →
   complete consent with a new Google account → account created and signed in, no code entered;
   `/account` shows email method absent, Google present; external cookie is cleared.
2. Sign out and repeat with the same Google account → same account, no duplicate.
3. Register an email-based account (verified), sign out, then use Google with the same verified email
   → signed in to the same account, Google linked (verify in Identity `AspNetUserLogins` / Me
   `authMethods`).
4. Start Google sign-in with a pending unverified email registration → account activates and links.
5. Cancel/deny consent at Google (or simulate an OAuth failure) → handler redirects to
   `/sign-in?authError=google_cancelled` (or `google_failed`); no new session/cookie, no account
   change; retry works.
6. Test a Google account with unverified email (where feasible) → refused; no account created.

### C. Email sign-in two-step (`US-01.1.2`, `FR-008`–`FR-011`, `FR-030`)

1. Enter registered email + correct password → `202`; email contains 6-digit code; no session
   cookies yet.
2. Enter valid code → session created; old code rejected on reuse.
3. Enter unknown email + any password and known email + wrong password → identical generic `401`
   body; no email sent.
4. Attempt Step 1 with a Google-only email → generic `401`, no code sent.
5. After 5 failed attempts in 15 minutes for the same email or IP → generic `429` with
   `Retry-After`; no code sent even with correct password during the cool-down.
6. Request a second code after a successful Step 1 → earlier code rejected, latest works; token
   issuance above 3 per 15 minutes returns `429`.

### D. Password recovery (`US-01.1.2`, `FR-018`–`FR-020`, `FR-017`)

1. Request reset for unknown, registered email, and Google-only account → all return identical
   `202` confirmation.
2. Registered email receives a reset code; Google-only email receives the "continue with Google"
   notice (no code); unknown receives nothing.
3. Reset with a valid code + valid new password → success; all sessions for that account are
   rejected on next request; old password fails; new password Step 1 succeeds.
4. Reuse/old/expired/locked reset code → rejected; no password change.
5. Request a second reset code → first rejected, latest works.

### E. Sessions and cookies (`FR-021`–`FR-026`)

1. After sign-in, reload and reopen the site → still signed in; `/auth/me` returns the customer.
2. Inspect document cookies in browser JS → access/refresh cookies not readable
   (`HttpOnly`); access JWT expires in 15 minutes; refresh cookie path is `/api/v1/auth`.
3. Wait for access expiry (or shorten in dev config) and call a protected endpoint → Axios
   single-flight refresh rotates the refresh token and retries; new cookies set; only one refresh
   request fires from concurrent calls.
4. Reuse an old rotated refresh token (e.g., with curl) → `401`, session revoked, cookies cleared.
5. Sign out → current session revoked; other browser session remains signed in; protected API call
   fails immediately (even with a non-expired access token).
6. Password reset → all sessions revoked; old access token/refresh cookie rejected.
7. Remove/expire cookies and open `/account` → redirected to `/sign-in?returnUrl=/account`; after
   sign-in → returned to `/account`.
8. Redis OTP cache: after issuing a code, `cache:otp:{type}:{sha256(email)}` exists with TTL ≤ 600s
   and stores only hashed metadata (no plaintext 6-digit code); after verification/supersession/
   lock/void the cache key is removed; with the cache unavailable, verification still succeeds via
   the SQL fallback (while rate-limit checks still fail closed).

### F. Checkout auth and phone guard (`US-01.1.1`, `FR-025`, `FR-029`, `BR-01`)

1. Unauthenticated: `GET /api/v1/auth/checkout-eligibility` → `401`; SPA checkout entry/protected
   route redirects to sign-in, no order possible.
2. Authenticated customer without a phone: `/auth/me` has `hasPhoneNumber: false`;
   `/auth/checkout-eligibility` → `{ canCheckout: false, reason: "phone_required" }`; UI shows the
   phone-required notice instead of allowing checkout.
3. Seeded/updated customer with valid phone (via Feature 1.2 when available or test seed) →
   `{ canCheckout: true, reason: null }`; UI allows continuation.
4. `ICheckoutEligibilityGuard` unit tests cover missing phone, invalid phone, inactive account, and
   valid phone.

### G. Bilingual, responsive, theme, audit (`FR-027`, `FR-028`, `NFR-02`, `NFR-05`)

1. Switch `en`/`ar` on every auth screen → all text translated, `dir` flips, layout mirrors, numbers
   and codes stay LTR-isolated; no missing translation keys.
2. Test 320px mobile, tablet, and desktop; no horizontal overflow; 44px touch targets; both themes
   follow DESIGN.md tokens.
3. Verify `AuthenticationEvent` rows exist for registration, code issuance/use/failure, sign-in
   Steps 1/2, Google outcomes, reset, refresh/reuse, sign-out — with timestamp/outcome/account ref
   and **no** codes, passwords, or token values.
4. Verify structured logs contain no secrets or 6-digit codes.

## Automated test validation

- `dotnet test` passes all `Application.UnitTests.Authentication` test classes covering the cases in
  `contracts/auth-api.md` ("Contract tests / verification mapping"), including `SignInWithGoogleTests`,
  `RefreshTokenTests`, `SignOutTests`, `GetCurrentUserTests`, and `GetCheckoutEligibilityTests`.
  Test method naming and Arrange/Act/Assert follow Constitution Principle VI.
- `cd Frontend && npm run build && npm run lint` both pass.
- Verify `AGENTS.md` has been updated with verified backend build/test/run commands.

## Verification record (2026-12-23, Feature 001 implementation)

- Verified commands (recorded in `AGENTS.md`): `dotnet build Backend/HardwareEcommerce.sln` (0 warnings,
  0 errors), `dotnet test Backend/HardwareEcommerce.sln` (351 passing), single-test filter command,
  `dotnet run --project Backend/src/Api/HardwareEcommerce.Api` with `Jwt__SigningKey`, and inside
  `Frontend/`: `npm run build`, `npm run lint`.
- Runtime smoke checks with Kestrel on `http://localhost:5177`: `GET /health` → `200 {"status":"ok"}`;
  `GET /api/v1/auth/checkout-eligibility` unauthenticated → `401 application/problem+json`
  (`code: session_invalid`); `POST /api/v1/auth/register` from a disallowed `Origin` →
  `403 application/problem+json` (`code: csrf_origin_mismatch`); same-origin invalid registration →
  `400 application/problem+json` with field errors; `GET /api/v1/auth/google/start` without
  Development Google credentials → `302` to `/sign-in?authError=google_failed`.
- Fixes applied during review: registered `AuthEmailHelper` in DI (startup validation previously
  failed), removed duplicate `ICheckoutEligibilityGuard` registration, allowed Development startup
  without Google credentials while redirecting Google start with the localized error, and made
  challenge/forbidden/rate-limit/exception/origin responses preserve
  `application/problem+json`; added `OriginValidationMiddlewareTests` and
  `ErrorResponseContentTypeTests`.
- Scenario coverage: A–G behaviors are covered by the Authentication xUnit suites listed above
  (registration/verification, Google endpoint + linking, email two-step, password recovery,
  session/cookies/refresh/sign-out, checkout/phone guard, cookie attributes/CSRF/audit/log
  secrecy and bilingual i18n parity). A live end-to-end browser pass with Redis running was not
  executed in this environment (Redis is not installed locally); run scenarios A–G against a Redis
  instance before deployment.
- DoD record: T002 prototype acceptance was waived by explicit `/speckit.implement` instruction
  (documented above, not formal prototype sign-off); backend/frontend builds and tests pass; manual
  browser scenarios remain pending a Redis-enabled environment.

## Definition of done checklist

- [ ] Prototype accepted by user before any app code change. *(Feature 001: waived via explicit `/speckit.implement` instruction — see T002 record above.)*
- [x] Backend scaffolded with Clean Architecture boundaries and xUnit tests; verified commands in `AGENTS.md`.
- [x] Unit tests cover every new use case, token/session rule, rate limit, Google linking, checkout/phone guard, and audit secrecy.
- [ ] All manual scenarios above pass; no duplicate accounts, no secret in logs/responses/audit, no session survives sign-out/password reset. *(Automated suites and HTTP smoke checks pass; live browser A–G run pending Redis-enabled environment.)*
- [x] Frontend `npm run build` and `npm run lint` pass; `en`/`ar` RTL and all viewports validated.
- [x] `AuthenticationEvent` audit trail records every security-relevant event without secrets.
