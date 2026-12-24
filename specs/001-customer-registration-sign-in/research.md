# Phase 0 Research: Customer Registration & Sign-In

**Feature**: `001-customer-registration-sign-in` | **Date**: 2026-12-23

All `NEEDS CLARIFICATION` items from the Technical Context are resolved below. Product decisions
confirmed by the user on 2026-12-23 are treated as fixed; defaults marked **[Assumption]** come
from the spec and remain configurable/reviewable.

---

## R1. Backend solution scaffold and dependency direction

**Decision**: Create `Backend/HardwareEcommerce.sln` targeting `net10.0` with four source projects
(`Api`, `Application`, `Domain`, `Infrastructure`) and one xUnit test project
(`tests/Application.UnitTests`). Dependencies: `Api -> Application -> Domain`,
`Infrastructure -> Application/Domain`, `Api -> Infrastructure` only for composition-root DI.
Domain references no NuGet packages.

**Rationale**: Required by Constitution Principle IV and `AGENTS.md`. The machine has .NET SDK
11.0.101 and the .NET 10 runtime/shared framework (`Microsoft.AspNetCore.App 10.0.16`,
`Microsoft.NETCore.App 10.0.16`), so targeting `net10.0` matches the reference baseline.

**Alternatives considered**:
- Target `net11.0` because only the SDK 11 is installed: rejected; constitution/reference baseline
  is .NET 10 and the .NET 10 runtime is present.
- Single API project: rejected; violates mandated Clean Architecture boundaries.
- Separate test projects per layer: deferred; the constitution mandates
  `Application.UnitTests.<Feature>`; additional projects can be added when integration test
  infrastructure exists.

**Verification follow-up**: After scaffolding, run `dotnet build` and `dotnet test`, then record the
verified commands in `AGENTS.md` (do not document unverified commands).

---

## R2. ASP.NET Core Identity with `UserManager` (user-confirmed 2026-12-23)

**Decision**: Use ASP.NET Core Identity as the account/password system with `UserManager<User>`:
- Domain `User : IdentityUser<Guid>` (Identity supplies `Id`, `UserName`, `Email`,
  `NormalizedEmail`, `EmailConfirmed`, `PasswordHash`, `PhoneNumber`, `SecurityStamp`,
  `ConcurrencyStamp`, etc.; the entity adds `FullName`, `Role`, `CreatedAt`, `UpdatedAt?`,
  `LastSignInAt?`). `Role` is a `UserRole` enum field with explicit values **1 = Employee,
  2 = Customer, 3 = Admin** (user-confirmed 2026-12-23). One Identity user entity serves all
  roles; this feature always creates `Role = UserRole.Customer` and never accepts a role from the
  client. Employee/admin accounts are future epics and use the same `User` entity and
  `GetCurrentUser` query.
- Infrastructure `AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>` and
  `services.AddIdentityCore<User>().AddEntityFrameworkStores<AppDbContext>()`. The Identity role
  tables may exist from the base context but authorization uses the `User.Role` field, not
  `AspNetUserRoles`/role claims.
- Handlers inject `UserManager<User>` and use `CreateAsync(user, password)`,
  `CheckPasswordAsync`, `FindByEmailAsync`, `FindByLoginAsync`, `AddLoginAsync`, `GetLoginsAsync`,
  `HasPasswordAsync`, `RemovePasswordAsync`/`AddPasswordAsync` (new password after code
  verification), `UpdateAsync`. Identity's hasher and password policy options do the hashing.
- Authentication is still our own CQRS handlers and JWT cookie scheme; Identity cookie schemes,
  default UI, and `SignInManager` login flow are not used. Google logins are stored by Identity's
  external login store (`AspNetUserLogins` via `UserManager.AddLoginAsync`), not a custom table.

**Transaction note**: Identity stores and `IUnitOfWork` use the same scoped `AppDbContext`.
Handlers open an EF Core transaction through the UoW (which wraps that context) so
`UserManager.CreateAsync`/`UpdateAsync`/`AddLoginAsync`, `Otp` inserts/supersedes, and
`UserSession` creation commit or roll back atomically (`FR-002`–`FR-004`). Concurrent duplicate
`CreateAsync` hitting the unique `NormalizedEmail` index is mapped to the duplicate-email path.

**Rationale**: The user's instruction (2026-12-23) is to let Microsoft Identity handle accounts and
password hashing through `UserManager` using a single `User` entity with a role field
(1 Employee, 2 Customer, 3 Admin), and to use `Microsoft.AspNetCore.Authentication.Google` for
Google sign-in. `UserManager<User>` with EF Identity stores requires an `IdentityUser<Guid>`-derived
entity, so `User` lives in Domain and Domain takes the Identity package reference. That is the one
deviation from the "Domain has zero external dependencies" rule; it is recorded in `plan.md` →
Complexity Tracking as user-directed.

**Alternatives considered**:
- Pure-Domain `User` + `IPasswordHasher<User>` (previous plan): rejected by the user's explicit
  direction to use `UserManager`.
- Separate `ApplicationUser : IdentityUser<Guid>` in Infrastructure plus a separate Domain
  customer: rejected; one Identity `User` with `Role` is the user's explicit model.
- Custom password hashing (BCrypt/Argon2): rejected; user directed Microsoft Identity/`UserManager`.

---

## R3. OTP entity design (6-digit codes) with Redis OTP cache

**Decision**: Represent every emailed action code as an `Otp` aggregate row in SQL Server, with an
`OtpType` enum (`VerifyEmail = 1`, `EmailSignIn = 2`, `ResetPassword = 3`) and `OtpStatus` enum
(`Pending`, `Used`, `Superseded`, `Locked`, `Expired`). Code = cryptographically random 6-digit
number (`RandomNumberGenerator.GetInt32(0, 1_000_000)`, zero-padded). Store only an HMAC-SHA256 hash
of `otpType + ":" + customerId + ":" + code` with a server-side pepper from configuration (never
the plaintext). Each row records `Type` (`OtpType`), owning account, issuance/expiry (10 minutes
default), failed attempt count (max 5), status, and timestamps. Issuing a new OTP for the same
account + `Type` marks all earlier `Pending` OTPs for that account + `Type` as `Superseded` in the
same transaction before inserting the new one. Verification looks up the current `Pending` OTP for
account + `Type` (created within limits), checks expiry/lock, compares hashes in constant time,
increments `FailedAttempts` on mismatch, and locks at 5 failures. Tokens are not bound to a
browser/device (`FR-007`); the owner is resolved by normalized email supplied with the code.

**Redis OTP cache (user-confirmed 2026-12-23)**: Add `ICacheService` in Application and
`RedisCacheService` in Infrastructure using `StackExchange.Redis` (JSON serialization, TTL).
Active OTP lookup uses cache-aside keyed by `cache:otp:{type}:{sha256(email)}` storing only OTP
metadata (`OtpId`, `UserId`, `Type`, `CodeHash`, `ExpiresAt`, `FailedAttempts`, `Status`) — never
plaintext codes. TTL equals remaining OTP expiry (≤ 10 minutes). SQL is authoritative: writes
commit to SQL first then update cache; state changes (supersede, use, lock, void, expire, reset
invalidation) remove/invalidate the cache entry; cache misses populate from SQL; Redis cache errors
fail open to SQL and are logged without secrets (rate-limit counters remain fail-closed). The cache
is an optimization only and never replaces the transactional filtered unique index.

**Rationale**: Identity's built-in `DataProtectorTokenProvider` issue is it does not natively provide
6-digit numeric codes, persisted attempt limits, latest-token-supersedes-all, or a dedicated
`Locked` status per OTP. A persisted OTP row is required for `FR-005`, `FR-006`, `FR-010`,
`FR-019`, `FR-020` and makes audit/idempotency testable. HMAC hashing means a database leak does
not expose usable codes and prevents rainbow-table lookup of a 6-digit space. The Redis cache gives
fast OTP verification lookups across instances while SQL keeps correctness under concurrency and
cache failures.

**Alternatives considered**:
- ASP.NET Core Identity `GenerateUserTokenAsync`/`DataProtectorTokenProvider`: long opaque strings,
  no per-OTP attempt counter or `OtpType`-scoped "latest only" semantics without custom derivation.
  Rejected.
- Store plaintext codes or plain SHA-256(code): plaintext fails security; plain SHA-256 of only
  1,000,000 possibilities is brute-forceable. Rejected.

---

## R4. Distributed rate limiting

**Decision**: Implement rate limiting as an Application abstraction (`IRateLimiter`) with a Redis
backend using atomic `INCR` + `PEXPIRE` (Lua script) fixed-window counters:
- Token issuance for registration/resend/sign-in/reset: 3 per 15 minutes per normalized email
  (key includes `OtpType` for audit clarity; spec default).
- Email sign-in Step 1 failed attempts: 5 per 15 minutes per normalized email **and** per client
  IP; cleared after successful sign-in or window expiry; while limited, return a generic 429
  response without issuing tokens/sending email.
- Per-token verification attempts: enforced on the token row (max 5).
ASP.NET Core's built-in rate limiting middleware is used only for coarse IP/abuse throttling on
all auth endpoints; exact per-email/per-IP business limits live in Application handlers via
`IRateLimiter` so they are testable and share behavior across load-balanced instances.

**Rationale**: Constitution baseline includes Redis and rate limiting; in-memory middleware alone
would fail in multi-instance deployments and cannot key on business identifiers (email) with
temporary cool-down and reset-on-success behavior. IP extraction uses forwarded headers only when
configured with trusted proxies.

**Alternatives considered**:
- Built-in `AddRateLimiter` partition keys only: process-local, no reset-on-success or per-email
  semantics; rejected as the sole mechanism.
- SQL-based counters: extra write load and lock contention on auth hot path. Rejected.

---

## R5. Session credentials: JWT access + rotating refresh in HttpOnly cookies

**Decision**:
- On successful authentication (`VerifyRegistrationEmail`, `VerifyEmailSignInToken`,
  `SignInWithGoogle`), create a `UserSession` row and issue:
  - `heg_access`: signed JWT (HS256 or asymmetric per configured signing key; issuer/audience
    validated), 15-minute lifetime, claims `sub` (customer id), `sid` (session id), `jti`, `typ=access`,
    `amr` (auth method), no email/name PII in the token. Cookie: `HttpOnly`, `Secure`,
    `SameSite=Lax`, `Path=/`, `Max-Age=900`.
  - `heg_refresh`: cryptographically random 256-bit opaque value. Store SHA-256 hash in
    `SessionRefreshToken` linked to the session, with its own expiry (30 days from issue). Cookie:
    `HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/api/v1/auth`, `Max-Age=2592000` (sliding).
- `POST /auth/refresh` validates the refresh cookie, rotates it: current token is marked rotated
  (`ReplacedByTokenId`), a new refresh token is inserted, session expiry slides to now + 30 days,
  and a new access JWT is issued. Presenting an already-rotated/revoked refresh token is treated as
  reuse: revoke the whole session (all its refresh tokens) and return 401.
- Refresh rotation is serialized per session with a transaction + row version/concurrency token so
  concurrent refreshes cannot mint two live tokens; the loser is rejected as reuse or retried
  once by the client's single-flight axios queue.
- Access JWT validation includes session status check (session not revoked/expired) through a
  lightweight in-request SQL validation hook, so sign-out/password reset takes effect immediately
  even before the 15-minute access token expires.
- Logout revokes only the current session (`FR-023`; multiple concurrent sessions allowed).
  Password reset revokes **all** sessions and all pending email tokens for the account
  (`FR-019`).
- CSRF: cookies are `SameSite` protected and all unsafe methods (`POST/PUT/PATCH/DELETE`) validate
  the `Origin`/`Referer` header against an allowed-origin list (config), rejecting mismatches with
  403. This avoids a second token cookie while blocking cross-site form posts.

**Rationale**: Matches the user's explicit direction (backend-issued JWT access/refresh tokens in
cookies read by the backend, task-managments reference) and `FR-021`/`FR-026`. Opaque rotated
refresh tokens give server-side revocation and reuse detection that pure stateless refresh JWTs
cannot. Immediate session-status check prevents "logged out but access token still valid" gaps.

**Alternatives considered**:
- Access + refresh both stateless JWTs: cannot revoke on logout/reset or detect refresh reuse
  reliably. Rejected.
- Server-side session cookie only (no JWT): contradicts user direction for JWT tokens in cookies.
  Rejected.
- Tokens in `localStorage`: violates `FR-026` (not accessible to page scripts). Rejected.
- `SameSite=None`: unnecessary for same-site SPA/API and weakens CSRF posture. Rejected.

---

## R6. Google sign-in with `Microsoft.AspNetCore.Authentication.Google` (user-confirmed 2026-12-23)

**Decision**: Use ASP.NET Core's built-in Google authentication handler instead of a custom OIDC
client. The handler owns the OAuth authorization-code exchange, state/correlation, nonce, and
callback validation.
- API composition: `AddAuthentication()` registers our cookie-JWT scheme as default;
  `AddGoogle(...)` configures `ClientId`, `ClientSecret`, `CallbackPath =
  "/api/v1/auth/google/signin-google"`, `SignInScheme = "External"` (a temporary Identity external
  cookie scheme), scopes `openid email profile`, and event handlers:
  - `OnRemoteFailure` (includes user cancel/`access_denied`): redirect to
    `{frontend}/sign-in?authError=google_cancelled|google_failed`, delete external cookie, no
    account/session changes.
  - `OnTicketReceived`/claim mapping: surface `sub`, `email`, `email_verified` claims.
- `GET /api/v1/auth/google/start?returnUrl=/...` is a thin controller action (no custom start use
  case): validates `returnUrl` is a local relative path, then returns
  `Challenge(GoogleDefaults.AuthenticationScheme, properties with RedirectUri =
  "/api/v1/auth/google/signin-callback")`. The Google handler redirects the browser to Google.
- Google redirects back to the handler callback path; the handler validates and stores the external
  principal in the External cookie scheme, then redirects to the app callback route
  `/api/v1/auth/google/signin-callback`. That controller action calls
  `HttpContext.AuthenticateAsync("External")`, deletes the external cookie, and sends the
  `SignInWithGoogle` command with provider `"Google"`, provider key (`sub`), email, `email_verified`.
- `SignInWithGoogle` is the single Google use case (it replaces the former `StartGoogleSignIn` and
  `CompleteGoogleSignIn`; no custom callback-completion use case exists). It uses `UserManager` and
  operates only on `User.Role == UserRole.Customer` (1 = Employee, 2 = Customer, 3 = Admin):
  - `FindByLoginAsync("Google", providerKey)` → existing linked customer user (`Role = Customer`,
    active): sign in.
  - else `FindByEmailAsync(normalizedEmail)` → if the user has `Role = Customer` and no different
    Google login, link via `AddLoginAsync`; if registration is pending (`EmailConfirmed == false`),
    verified Google email proves ownership → set `EmailConfirmed = true` via `UpdateAsync`; sign in
    (`FR-014`). A matched `Employee`/`Admin` user or an already-differently-linked user fails
    without modifying the account.
  - else create active `User` with `CreateAsync(new User { ..., Role = UserRole.Customer },
    password: null)` (Role always server-set, client cannot choose it; Google-only, no password),
    `AddLoginAsync`, sign in (`FR-013`).
  - Requires `email_verified == true` and non-empty email; otherwise `Error` → redirect with
    `authError=google_unverified_email`; no account/session (`FR-015`).
- All success paths create `UserSession` + refresh token and issue the `heg_access`/`heg_refresh`
  cookies before redirecting to the validated local `returnUrl` (default `/account`).
- A customer has at most one Google login: enforced in the handler (check `GetLoginsAsync`) and by a
  unique index on `(UserId, LoginProvider)` over `AspNetUserLogins`.
- Google-only accounts (`HasPasswordAsync == false`) cannot use email sign-in Step 1 or reset a
  password; a forgot-password request for such an account sends the informational Google notice
  email while the HTTP response stays generic (`FR-017`, `FR-018`).

**Rationale**: User direction (2026-12-23) is to use `Microsoft.AspNetCore.Authentication.Google`;
the handler removes custom discovery/PKCE/state code and Google's OIDC validation from our
codebase, and `UserManager` external logins integrate naturally with the Identity account model.
The backend still completes the session and issues our cookie JWTs.

**Alternatives considered**:
- Custom OIDC authorization-code + PKCE via `HttpClient` and discovery document (previous plan):
  explicitly rejected by the user.
- Google Identity Services ID-token-only flow posted from the frontend: still custom token
  validation; rejected in favor of the built-in handler.
- ASP.NET Core `AddGoogle` + `SignInManager.ExternalLoginSignInAsync`: `SignInManager` issues
  Identity cookie sessions, which conflicts with our JWT cookie session contract; we use `AddGoogle`
  for the external handshake and our `SignInWithGoogle`/`UserManager` flow for account resolution and
  session issuance. Rejected as the session mechanism.

---

## R7. Transactional email delivery and failure handling

**Decision**: Define `IEmailSender` in Application and implement `SmtpEmailSender` in Infrastructure
using MailKit with settings from configuration (`Email:SmtpHost/Port/User/Password/From/UseStartTls`).
Local/dev uses a logging/file sender that writes rendered emails to a local dev mailbox folder so no
real email is needed; tests mock `IEmailSender`. Emails are rendered server-side in English and
Egyptian Arabic (plain text + HTML, both languages included or selected by request `Accept-Language`
/ persisted preference) with code, `OtpType`, expiry minutes, and no other secrets. Sending happens
after the token row is committed; if delivery throws, mark the just-issued token `Superseded`/voided
(no active code remains), record a failure audit event, return `Error.Failure("email_delivery_failed")`
so the UI shows retry, and never activate/create a session for `VerifyRegistrationEmail` (not yet
verified anyway). For sign-in Step 2 token issuance failure, Step 1 token is voided and the
customer is told to retry sign-in. Password reset request on delivery failure still returns 202
generically? — No: spec FR-006 is about registration; for reset, delivery failure returns the
generic 202 to avoid account enumeration, logs the failure, and the retry path is available.
Rate limits still apply on resend.

**Rationale**: `FR-006` requires a clear retryable failure and no side effects; provider-agnostic
SMTP works with the "Email Service Provider" dependency without hardcoding a vendor. Rendering in
Infrastructure keeps Application free of template I/O.

**Alternatives considered**:
- Provider SDK (SendGrid/Mailgun): no provider chosen by stakeholders; adds vendor lock-in. Rejected.
- Background outbox worker: adds infrastructure not needed for MVP; email failure semantics in
  `FR-006` are simpler with synchronous send + rollback/voiding token. Revisit when notification
  epic (Epic 16) defines delivery-failure behavior (currently a PRD §14 open item).

---

## R8. Frontend stack additions and architecture

**Decision**: Add the constitution/reference-mandated libraries not yet in `Frontend/package.json`:
`react-router` v7 (data router/config routes), `@tanstack/react-query`, `axios`, `formik`, `yup`,
`i18next`, `react-i18next`, `framer-motion`, `sonner`. Do not add a competing HTTP/state/form/i18n
library. Implement:
- `src/config.ts` endpoint builders (`API_BASE_URL` from `VITE_API_URL`, default `/api/v1`).
- `src/lib/apiClient.ts`: Axios instance `withCredentials: true`; response interceptor on 401
  attempts one `POST /auth/refresh` via a single-flight promise queue; failed refresh dispatches
  signed-out state and redirects to `/sign-in?returnUrl=...`; auth endpoints can opt out of the
  queue. `refresh` cookie path matches `/api/v1/auth`.
- TanStack Query for server state (mutations for register/verify/sign-in/refresh/logout, query for
  `/auth/me`, invalidation on auth change). Redux Toolkit `authSlice` for current user/session
  status and `uiSlice` for language/theme (persisted to `localStorage`).
- React Router config routes with `RequireCustomer` (redirects to `/sign-in?returnUrl=...` preserving
  the intended destination) and `GuestOnly` wrappers. Guards are UX-only; API remains authoritative.
- i18next namespaces `common` and `auth`, with `en` and `ar` JSON files; switching language updates
  `<html lang dir>`, and `localStorage` persistence.
- Styling: port `Frontend/DESIGN.md` tokens (warm paper/graphite/vermilion light + after-hours dark,
  Inter + Readex Pro self-hosted fonts from `Prototypes/assets/fonts/`, radius/spacing/shadow
  tokens, `html[dir="rtl"]` Readex Pro + zero letter-spacing, LTR-isolated tabular numerals) into
  Tailwind v4 CSS variables in `src/index.css`; build buttons/inputs/forms with shadcn/ui primitives
  and `components/auth/` components. No hardcoded palette values in components.

**Rationale**: Matches Constitution Principle V and `AGENTS.md` reference conventions; avoids
choosing new competing libraries; makes auth flows resumable and bilingual.

**Alternatives considered**:
- Fetch + Redux thunks + custom forms: contradicts reference patterns. Rejected.
- React Hook Form / Zod / SWR: competing libraries; rejected per constitution.

---

## R9. Prototype gate and design execution

**Decision**: Before any `Frontend/src` or `Backend/` production code is written, create
`Frontend/Prototypes/customer-registration-sign-in.html` with assets
`assets/customer-registration-sign-in.css` and `.js`. It opens directly in a browser (no build
step), uses the same token blocks and self-hosted fonts as `storefront-homepage.html`, and includes
a review-only state bar to switch: light/dark theme, `en`/`ar` (RTL), mobile/tablet/desktop
viewports, and states (loading, signed-out/empty, success, validation error, invalid/expired/locked
code, rate-limited, email delivery failure, Google cancelled/error, session expired, permission
restricted). Screens: Register → Verify email; Sign in Step 1 → Step 2; Forgot password → Reset
password; Google continue states; signed-in Account confirmation with sign-out; protected
route/checkout gate showing sign-in redirect and phone-required notice. Use clearly labeled
synthetic demo data only, no fabricated claims. Implementation tasks MUST stop after prototype
delivery and wait for explicit user acceptance or revisions.

**Rationale**: Constitution Principle II is non-negotiable; `DESIGN.md` was captured from the
accepted homepage prototype and must be followed rather than inventing a new visual style.

**Alternatives considered**:
- Build UI directly in React: violates the prototype gate. Rejected.
- Reuse homepage prototype markup as-is without auth screens: doesn't show the real flow/states.
  Rejected.

---

## R10. Localization, RTL, and accessibility details

**Decision**: Every auth string exists in both `en` and `ar` dictionaries with Egyptian Arabic
register (per `Frontend/PRODUCT.md`). Error messages map from server problem codes to localized
user messages, with a generic fallback. Forms use Formik + Yup client-side validation mirroring
server FluentValidation rules (full name required, valid email, password min 8 chars with clear
guidance), server remains authoritative. Inputs have labels, `aria-invalid`, `aria-describedby`,
inline errors, and focus moves to first invalid field. Code inputs use a single accessible numeric
input (`inputMode="numeric"`, `autoComplete="one-time-code"`, maxlength 6) rendered LTR-isolated.
Animations respect `prefers-reduced-motion`.

**Rationale**: Satisfies `FR-027`, `NFR-02`, `NFR-03`, and DESIGN.md accessibility/motion rules;
the spec does not claim a specific WCAG level, so no compliance level is asserted.

**Alternatives considered**: Six separate code boxes: more complex for paste/RTL/screen readers;
single input with numeric formatting is simpler and more accessible.

---

## R11. Authentication audit trail and logging

**Decision**: Persist an append-only `AuthenticationEvent` row for every security-relevant event:
registration submitted/updated, verification code issued/verified/failed/locked/superseded, email
delivery failed, sign-in Step 1 success/failure/rate-limited, sign-in Step 2 success/failure,
Google start/success/failure/link/activation, password reset requested/completed/failed,
session created/refreshed/refresh-reuse-detected/revoked, sign-out. Fields: `Id`, `UserId`
(nullable when unknown), `Email` only when known/required? Prefer storing normalized email hash or
email (spec says account reference when known, no token values/passwords); `EventType`, `Outcome`,
`OccurredAt` (UTC), `IpAddress` (truncated/hashed as configured), `UserAgent` (optional),
`ReasonCode`. Emit structured Serilog events with correlation id and without secrets. The
Authentication feature's events are separate from the general employee audit history; future
admin-facing audit log integration can project/query this table.

**Rationale**: Satisfies `FR-028`, `NFR-09`, `NFR-05`. Never stores codes, passwords, refresh
tokens, or access JWTs.

**Alternatives considered**: Application log files only: not queryable/durable for audit, and the
constitution expects audit history persistence. Rejected.

---

## R12. Checkout authentication gate and phone-number guard boundary

**Decision**:
- Server: publish default policy `CustomerOnly` requiring an authenticated access JWT whose `sid`
  maps to a live session whose `User` has `Role = UserRole.Customer` (2) and `EmailConfirmed = true`.
  Controllers/endpoints for protected customer actions use `[Authorize(Policy = "CustomerOnly")]`.
  Unauthenticated requests get 401 Problem Details; authenticated non-customer roles get 403.
- Checkout eligibility: Application abstraction `ICheckoutEligibilityGuard`
  (`EnsureCanCheckoutAsync(customerId) -> ErrorOr<Success>`), with domain rule: account active AND
  `PhoneNumber` present and valid. Expose `GET /api/v1/auth/checkout-eligibility` returning
  `{ canCheckout, reason }` for the SPA UX and future checkout endpoints must call the guard;
  this feature includes unit tests for the guard. Full checkout/order creation belongs to Epic 06,
  so no checkout endpoint is built here.
- Phone number: NOT collected at registration (`FR-001`, `FR-029`). `User` stores an
  optional phone; format validation uses an `EgyptianPhoneNumber` value object accepting local
  `01[0125]xxxxxxxx` or international `+20 1[0125]xxxxxxxx` (normalized to E.164 `+201...`).
  Adding a phone UI/API is Feature 1.2 (profile); this feature exposes `hasPhoneNumber` in
  `/auth/me` and enforces the guard at order-creation boundaries. The format is an **[Assumption]**
  and configurable.
- Frontend: `RequireCustomer` guard redirects unauthenticated visitors to
  `/sign-in?returnUrl=<encoded intended path>` and returns them after success (`FR-022`,
  `US-5`). Checkout entry points (future epic) call `useCheckoutGate`, which checks
  `/auth/checkout-eligibility` and routes to sign-in or shows a phone-required notice. Prototype
  demonstrates these states.

**Rationale**: Satisfies `BR-01`, `FR-025`, `FR-029`, and `US-01.1.1` without implementing Epic 06
or Feature 1.2 prematurely.

**Alternatives considered**: Put phone in registration form: explicitly removed by user
clarification. Rejected. Implement checkout now: out of scope; rejected.

---

## R13. Testing strategy and defaults

**Decision**: Backend xUnit test classes under
`Application.UnitTests.Authentication` named `<UseCase>Tests` (e.g., `RegisterCustomerTests`,
`VerifyEmailSignInTokenTests`, `RefreshTokenTests`, `SignInWithGoogleTests`,
`GetCurrentUserTests`, `CheckoutEligibilityGuardTests`, and `SessionTests`, using Moq for
`IUnitOfWork` repositories, `UserManager<User>` (with a mocked `IUserStore` backing where
needed), and the other abstractions, each
test with Arrange/Act/Assert and `MethodName_Should_ExpectedBehavior_WhenCondition` naming,
`[Theory]`/`[InlineData]` for invalid inputs. Cover:
- registration validation, normalization, duplicate active email, pending-registration update,
  concurrent unique-email handling (simulated repository conflict), token supersession;
- code expiry, wrong code, attempt lock, wrong `OtpType`/email, single-use, resend rate limit;
- Step 1 generic error for unknown email/wrong password/Google-only account, per-email/per-IP rate
  limit, reset on success; Step 2 token rules;
- Google new account creation, returning link, linking to existing active/pending email, unverified
  email refusal, cancelled flow, no password for Google-only, forgot-password behavior;
- password reset token rules, session/token invalidation, password update;
- refresh rotation, sliding expiry, reuse detection revokes session, logout revokes current only,
  password reset revokes all sessions; JWT access expiry;
- checkout guard: unauthenticated (policy-level) and missing/invalid phone; audit events without
  secrets.
Frontend verification: `npm run build` and `npm run lint` inside `Frontend/` after each task group;
manual quickstart scenarios. No frontend test framework is added in this feature (not part of the
recorded stack).

**Rationale**: Constitution Principle VI and `AGENTS.md` testing discipline. Defaults are
consistent with the spec.

---

## Summary of resolved unknowns

| Unknown | Resolution |
|----------|------------|
| Backend framework version / scaffold | .NET 10, 4 Clean Architecture projects + xUnit test project |
| How to use Microsoft Identity | Single Identity `User : IdentityUser<Guid>` with `Role` field (`UserRole`: Employee=1, Customer=2, Admin=3), managed through `UserManager<User>` + Identity EF stores (user-directed Domain dependency recorded in Complexity Tracking) |
| How to implement 6-digit email codes | Persisted `Otp` with `OtpType` (`VerifyEmail`, `EmailSignIn`, `ResetPassword`), HMAC hash, expiry, attempts, supersession, plus Redis OTP metadata cache |
| Redis cache | `ICacheService`/`RedisCacheService` cache-aside for `cache:otp:{type}:{sha256(email)}` (hashed metadata only, TTL = expiry, SQL authoritative, cache errors fail open) |
| Distributed rate limiting | Redis atomic counters via `IRateLimiter` + ASP.NET Core limiter for coarse IP throttle |
| Session/token transport | JWT access (15m) + opaque rotating refresh (30d rolling) in HttpOnly/Secure/SameSite cookies; session status check; Origin validation |
| Google sign-in | `Microsoft.AspNetCore.Authentication.Google` external handler + `UserManager` external logins via `SignInWithGoogle` |
| Email delivery | `IEmailSender` + MailKit SMTP (dev file/log sender), localized templates, failure voids token |
| Missing frontend libraries | React Router v7, TanStack Query, Axios, Formik+Yup, i18next, Framer Motion, Sonner |
| Prototype | `Frontend/Prototypes/customer-registration-sign-in.html` + css/js, all flows/states/locales/viewports, blocking approval |
| Phone format / add-phone UI | Egyptian mobile E.164 format assumption; add-phone UI/API deferred to Feature 1.2; guard enforces before order |
| Test commands | Verify after scaffold, record in `AGENTS.md` |
