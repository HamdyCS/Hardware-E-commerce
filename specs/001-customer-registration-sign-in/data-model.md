# Data Model: Customer Registration & Sign-In

**Feature**: `001-customer-registration-sign-in` | **Date**: 2026-12-23

This feature introduces the Identity/authentication schema, centered on a single ASP.NET Core Identity
`User` entity with a role field. All timestamps are UTC (`datetimeoffset`). Secrets (passwords, action
codes, refresh tokens, access JWTs) are never stored or logged in plaintext except passwords as
Identity hashes. EF Core configurations and migrations live in
`Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Persistence`.

## Entity Relationship Overview

```text
User (IdentityUser<Guid>, Role field) 1 ─── * EmailActionToken
User 1 ─── * AspNetUserLogins (Google external login, managed via UserManager)
User 1 ─── * UserSession 1 ─── * SessionRefreshToken
User 1 ─── * AuthenticationEvent

Identity tables: AspNetUsers (User), AspNetUserLogins, AspNetUserTokens; AspNetRoles/
AspNetUserRoles/AspNetRoleClaims may exist from IdentityDbContext but are not used for
authorization (authorization reads the User.Role field)

Redis (not relational): rate-limit counters
```

---

## 1. User (ASP.NET Core Identity user)

One Identity user entity is used for all system roles. `Role` is a persisted field with explicit
values: **`Employee = 1`, `Customer = 2`, `Admin = 3`** (user-confirmed 2026-12-23). This feature
creates only `Customer` users (registration and Google sign-up always set `Role = UserRole.Customer`
and never accept a client-supplied role); employee/admin features consume the same entity and the
shared `GetCurrentUser` query later.

A `User` is pending (`EmailConfirmed = false`) or active (`EmailConfirmed = true`). It derives from
`IdentityUser<Guid>` and is managed through `UserManager<User>` (user-confirmed 2026-12-23; the
Domain Identity reference is a recorded constitution deviation in `plan.md` → Complexity Tracking).

**Identity-provided fields**

| Field | Constraints / Rules |
|---|---|
| `Id` | `Guid` (PK), generated on creation |
| `UserName` | Set to normalized email (required by Identity; never shown to the user) |
| `Email` | Required; normalized (trimmed, lowercase invariant) |
| `NormalizedEmail` | Unique index (`FR-004`, `SC-007`); used by `UserManager.FindByEmailAsync` |
| `EmailConfirmed` | `false` = pending; `true` = active. Activation sets `true` via `UserManager.UpdateAsync` |
| `PasswordHash` | `string` nullable; managed solely by `UserManager`/Identity hasher (`CreateAsync`, `AddPasswordAsync`, `RemovePasswordAsync`); nullable for Google-only accounts; never serialized or logged |
| `PhoneNumber` | `string(20)` nullable; Identity column. NOT collected at registration (`FR-001`, `FR-029`); when present must match Egyptian mobile format, stored normalized E.164 (`+201[0125]xxxxxxxx`), `PhoneNumberConfirmed = false`; not unique, not SMS-verified |
| `SecurityStamp` / `ConcurrencyStamp` | Identity-managed; updated on password/account changes; concurrency protection |
| `LockoutEnabled` / `AccessFailedCount` | Identity lockout is disabled (`LockoutEnabled = false`); failed-attempt throttling is handled by the Redis rate limiter per `FR-030` |
| `TwoFactorEnabled` | Always `false` in this feature |

**Feature fields added to User**

| Field | Type | Constraints / Rules |
|---|---|---|
| `FullName` | `string(200)` | Required, trimmed, non-empty (`FR-001`) |
| `Role` | `UserRole` (persisted as `int`) | Required; `Employee = 1`, `Customer = 2`, `Admin = 3`; registration and Google sign-up set `Customer`; not accepted from client input; used by server-side authorization policies (e.g., `CustomerOnly` requires `Role == Customer`) |
| `CreatedAt` | `DateTimeOffset` | Set on creation |
| `UpdatedAt` | `DateTimeOffset?` | Updated on pending-registration update / activation |
| `LastSignInAt` | `DateTimeOffset?` | Updated when a session is successfully established |

`UserManager<User>` and the `IUnitOfWork` repositories share the same scoped
`AppDbContext`/transaction; `UserManager` write methods participate in the unit-of-work transaction
so user, token, and session writes commit atomically.

**Invariants**
- One row per normalized email. The unique index on `NormalizedEmail` (and on `NormalizedUserName`
  from Identity) makes concurrent duplicate registration race-safe; the losing transaction handles
  the duplicate path (`FR-004`).
- `Role` is always set by server code: registration/Google sign-up → `Customer` (2). No auth
  request accepts a role field; clients cannot self-assign `Admin`/`Employee`.
- All flows in this feature apply only to users with `Role = Customer` (2). If an email/Google
  login matches an existing `Employee` or `Admin` user, registration follows the duplicate-email
  path without modifying that user, and Google sign-in fails without linking or creating a session
  (employee/admin authentication is Epic 02 scope).
- A pending user (`EmailConfirmed = false`) is never authenticated and cannot access protected
  actions (`US-01.1.1` scenario 2, `FR-024`).
- An active user (`EmailConfirmed = true`) must have either a `PasswordHash` (email-registered
  or Google-linked email account) or at least one external login in `AspNetUserLogins`
  (Google-created account); a Google-only account has `PasswordHash = null` (`FR-017`).
- Email changes are out of scope for this feature.

**State transitions**

```text
(new) ── RegisterCustomer (UserManager.CreateAsync, Role=Customer) ──▶ Pending (EmailConfirmed=false)
Pending ── RegisterCustomer (same email) ──▶ Pending (details updated via UserManager)
Pending ── valid registration code ──▶ Active (EmailConfirmed=true via UpdateAsync)
Pending ── verified Google email matches ──▶ Active (EmailConfirmed=true via UpdateAsync)
Active ── password reset ──▶ Active (password updated via UserManager; sessions/tokens changed)
```

No deletion, suspension, or admin lifecycle statuses are defined for this feature (employee/admin
account lifecycle is Epics 02/14 scope).

**Validation rules**
- `FullName`: required, trimmed, 1–200 characters.
- `Email`: standard email format validation, max 320 characters, normalized trim + lowercase.
- `Password` (input only; hashed by `UserManager`): required, 8–128 characters. Configure Identity
  `PasswordOptions` with `RequiredLength = 8`, `RequiredDigit/UpperCase/LowerCase/NonAlphanumeric =
  false` (no composition rule is defined by the spec); enforce the 128-character upper bound with a
  custom Identity `IPasswordValidator<User>` **[Assumption]**.
- `PhoneNumber`: optional at registration; when parsed, local `01[0125][0-9]{8}` or international
  `+201[0125][0-9]{8}`; normalized to `+201[0125][0-9]{8}` **[Assumption: Egyptian mobile format]**.
- `Role`: enum values only `1` (Employee), `2` (Customer), `3` (Admin); not a client input for this
  feature; assigned `Customer` by registration/Google sign-up.

---

## 2. EmailActionToken

A single-use, time-limited, attempt-limited 6-digit code delivered by email for exactly one purpose.
Also used for the sign-in second step (issued only after Step 1 credentials succeed).

| Field | Type | Constraints / Rules |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `UserId` | `Guid` (FK → User, cascade delete) | Required; target owner |
| `Purpose` | `EmailTokenPurpose` | `RegistrationVerification`, `EmailSignIn`, `PasswordReset` |
| `CodeHash` | `string(128)` | HMAC-SHA256 of `purpose:customerId:code` with server pepper from configuration; never the code |
| `IssuedAt` | `DateTimeOffset` | UTC issuance time |
| `ExpiresAt` | `DateTimeOffset` | `IssuedAt + 10 minutes` default (`FR-005`, `FR-010`), configurable |
| `FailedAttempts` | `int` | Starts 0; incremented on code mismatch; locked at 5 default |
| `Status` | `EmailTokenStatus` | `Pending`, `Used`, `Superseded`, `Locked`, `Expired` |
| `UsedAt` | `DateTimeOffset?` | Set when consumed |
| `SupersededAt` | `DateTimeOffset?` | Set when a newer token for the same account + purpose is issued |
| `LockedAt` | `DateTimeOffset?` | Set when attempt limit is exceeded |

**Indexes**
- `(UserId, Purpose, Status, ExpiresAt)` for current-token lookup.
- Filtered unique index on `(UserId, Purpose)` where `Status = Pending` — enforces at
  most one live code per account/purpose under concurrency.
- Filtered index on `Status`/`ExpiresAt` if needed for cleanup jobs (future).

**Rules**
- Code: cryptographically random integer `0..999999` formatted `D6`; stored only as `CodeHash`.
- 10-minute expiry; 5 failed verification attempts per token; single-use per token.
- Issuing a new token supersedes any existing `Pending` token for the same account + purpose within
  the same transaction (`FR-004`, `FR-005`, `FR-010`, `FR-020`).
- A token is valid only for its stored owner + purpose; the verification request's normalized email
  must resolve to the owning account and the requested purpose must match (`FR-005`, `FR-010`,
  `FR-019`).
- Verification must not depend on the browser/device that started the action (`FR-007`); anyone who
  supplies the matching email + valid unexpired unused code for the purpose is accepted.
- Email delivery failure voids the newly issued token (mark `Superseded`, no pending code) and no
  account becomes active or session created (`FR-006`).
- Passwords/token values are never written to `AuthenticationEvent` or logs.

**State transitions**

```text
(new) ── issue ──▶ Pending
Pending ── valid code presented for correct purpose/email ──▶ Used (terminal)
Pending ── newer code issued for same account+purpose ──▶ Superseded (terminal)
Pending ── 5 failed attempts ──▶ Locked (terminal)
Pending ── ExpiresAt passed ──▶ Expired (terminal; evaluated on verification or sweep)
Pending ── email delivery failed ──▶ Superseded (voided)
```

Only `Pending` can be consumed. `Used`, `Superseded`, `Locked`, and `Expired` always reject.

---

## 3. External login (Identity `AspNetUserLogins`, managed via `UserManager`)

Association between a customer account and a verified Google identity, stored by ASP.NET Core
Identity's external login store (`UserManager.AddLoginAsync` / `FindByLoginAsync` /
`GetLoginsAsync`). No custom external-link table.

| Field | Type | Constraints / Rules |
|---|---|---|
| `LoginProvider` | `string` | `"Google"` (`GoogleDefaults.AuthenticationScheme`) for this feature |
| `ProviderKey` | `string(255)` | Google `sub` claim; primary key part with `LoginProvider` (unique) |
| `ProviderDisplayName` | `string` nullable | `"Google"` |
| `UserId` | `Guid` (FK → User, cascade delete) | Required |

**Indexes / constraints**
- Identity primary key `(LoginProvider, ProviderKey)` — one Google identity maps to exactly one
  customer.
- Additional unique index `(UserId, LoginProvider)` — a customer has at most one Google login
  (`FR-014`); also checked in `SignInWithGoogle` via `GetLoginsAsync`.
- Linking only occurs after `Microsoft.AspNetCore.Authentication.Google` validates the external
  principal and `email_verified = true` (`FR-015`).

**Transitions**: created on first Google sign-in or when a verified Google email matches an existing
active/pending account. Not unlinked in this feature.

---

## 4. UserSession

An authenticated customer session established by email verification, email sign-in Step 2, or
Google sign-in. Multiple concurrent sessions per customer are allowed (`FR-021`).

| Field | Type | Constraints / Rules |
|---|---|---|
| `Id` | `Guid` (PK) | Session id (`sid` claim in access JWT) |
| `UserId` | `Guid` (FK → User, cascade delete) | Required |
| `AuthenticationMethod` | `AuthenticationMethod` | `Email` or `Google` |
| `CreatedAt` | `DateTimeOffset` | Session start |
| `LastRefreshedAt` | `DateTimeOffset?` | Last successful refresh rotation |
| `ExpiresAt` | `DateTimeOffset` | Rolling expiry = last activity + 30 days (initially `CreatedAt + 30 days`); extended on each successful refresh |
| `RevokedAt` | `DateTimeOffset?` | Set on sign-out, password reset, refresh-reuse detection |
| `RevocationReason` | `string(50)` nullable | `SignOut`, `PasswordReset`, `RefreshReuse` |
| `InitialIp` | `string(45)` nullable | Request IP at session creation |
| `UserAgent` | `string(512)` nullable | Truncated user agent |
| `RowVersion` | `byte[]` (rowversion concurrency token) | Protects concurrent refresh rotation |

**Rules**
- Active iff `RevokedAt == null` and `ExpiresAt > now`. Access JWT validation checks the `sid`
  session is active so sign-out/password reset takes effect immediately even though the access token
  has not yet reached its 15-minute expiry.
- Sign-out revokes only the current session (`FR-023`). Password reset revokes all sessions for the
  account (`FR-019`, `SC-009`).
- Access JWT lifetime is 15 minutes; refresh window is 30 days rolling and extended on successful
  refresh (`FR-021`).

**State transitions**

```text
(new) ── successful authentication ──▶ Active (ExpiresAt = now + 30d)
Active ── refresh success (rotation) ──▶ Active (ExpiresAt = now + 30d, LastRefreshedAt updated)
Active ── sign out ──▶ Revoked(SignOut) (terminal)
Active ── password reset ──▶ Revoked(PasswordReset) (terminal)
Active ── refresh token reuse detected ──▶ Revoked(RefreshReuse) (terminal)
Active ── ExpiresAt passed ──▶ Expired (terminal; evaluated on validation)
```

---

## 5. SessionRefreshToken

Stores the rotation chain for a session. The refresh cookie carries the opaque token; only its
SHA-256 hash is stored.

| Field | Type | Constraints / Rules |
|---|---|---|
| `Id` | `Guid` (PK) | |
| `SessionId` | `Guid` (FK → UserSession, cascade delete) | Required |
| `TokenHash` | `string(64)` | SHA-256 hex of random 256-bit token; unique index |
| `CreatedAt` | `DateTimeOffset` | Issuance time |
| `ExpiresAt` | `DateTimeOffset` | Matches session `ExpiresAt` at issuance |
| `RotatedAt` | `DateTimeOffset?` | Set when the token is consumed by a successful refresh |
| `RevokedAt` | `DateTimeOffset?` | Set on logout/reset/reuse handling |
| `ReplacedByTokenId` | `Guid?` (self FK) | Next token in the rotation chain |

**Indexes / constraints**
- Unique `TokenHash`.
- Filtered unique index on `(SessionId)` where `RotatedAt IS NULL AND RevokedAt IS NULL` — at most
  one currently active refresh token per session.

**Rules** (see research R5)
- Presenting a token that is current, unrotated, unrevoked, unexpired → rotate atomically inside a
  transaction: mark old token `RotatedAt`, insert new token, update session `ExpiresAt`/`LastRefreshedAt`,
  issue new access JWT and refresh cookie (`FR-021`).
- Presenting a rotated or revoked token belonging to a session → treat as reuse/tampering: revoke
  the session and all its tokens, record audit event, return 401 with cookies cleared.
- Concurrent refresh attempts on the same session: serialized via rowversion/transaction; only one
  can succeed; the other is invalidated/rejected.

**State transitions**

```text
(new) ── issue ──▶ Active
Active ── successful refresh ──▶ Rotated (terminal for reuse; linked to replacement)
Active ── logout/password reset ──▶ Revoked (terminal)
Active ── session expired ──▶ Expired (terminal)
Rotated/Revoked ── presented again ──▶ reuse detected → session revoked
```

---

## 6. AuthenticationEvent

Append-only audit trail for security-relevant authentication events (`FR-028`, `NFR-09`). Never
stores passwords, action codes, access JWTs, or refresh tokens.

| Field | Type | Constraints / Rules |
|---|---|---|
| `Id` | `long` identity (PK) | |
| `UserId` | `Guid?` (FK → User, `ON DELETE SET NULL`, nullable) | Account reference when known |
| `Email` | `string(320)` nullable | Normalized email when relevant/known (for unknown-email attempts, optional; no secrets) |
| `EventType` | `AuthenticationEventType` | Enum, see below |
| `Outcome` | `AuthenticationOutcome` | `Success`, `Failure`, `Blocked` |
| `ReasonCode` | `string(100)` nullable | Non-sensitive machine code (e.g., `invalid_credentials`, `rate_limited`, `token_expired`, `email_delivery_failed`) |
| `OccurredAt` | `DateTimeOffset` | UTC timestamp |
| `IpAddress` | `string(45)` nullable | Request IP (or hash, per privacy configuration) |
| `UserAgent` | `string(512)` nullable | Truncated |

**Event types**: `RegistrationSubmitted`, `RegistrationUpdated`, `VerificationCodeIssued`,
`EmailDeliveryFailed`, `RegistrationVerified`, `RegistrationVerificationFailed`,
`SignInStep1Succeeded`, `SignInStep1Failed`, `SignInStep1RateLimited`, `SignInTokenIssued`,
`SignInStep2Succeeded`, `SignInStep2Failed`, `GoogleSignInStarted`,
`SignInWithGoogleSucceeded`, `SignInWithGoogleFailed`, `GoogleLoginLinked`,
`GoogleAccountActivated`, `PasswordResetRequested`, `PasswordResetCompleted`,
`PasswordResetFailed`, `SessionCreated`, `TokenRefreshed`, `RefreshTokenReuseDetected`,
`SessionRevoked`, `SignedOut`.

**Rules**
- Written in the same UoW transaction as the business change where feasible; failed-attempt events
  recorded even when no business change occurs.
- Append-only; no update/delete paths exposed.
- Auth events are the feature's security record; the general employee audit history integration is
  out of scope (Epic 18).

---

## 7. Redis structures (non-relational)

| Key | Value | TTL | Rule |
|---|---|---|---|
| `rl:token:{purpose}:{sha256(email)}` | counter | 15 min | Token issuance limit: max 3 per 15 min per normalized email + purpose (`FR-005`, `FR-010`) |
| `rl:signin:email:{sha256(email)}` | counter | 15 min | Failed Step 1 attempts: max 5 per 15 min per email (`FR-030`); cleared on successful sign-in |
| `rl:signin:ip:{ip}` | counter | 15 min | Failed Step 1 attempts: max 5 per 15 min per IP (`FR-030`); expires naturally (not cleared by unrelated success) |

Google OAuth state/nonce/correlation is owned by `Microsoft.AspNetCore.Authentication.Google`
(its correlation cookie plus the temporary Identity External cookie scheme), not stored in Redis.

The exact counters are configurable options with the spec defaults above. Redis failures must fail
closed for rate-limit-protected auth actions (return generic error) and be logged without secrets.

---

## Traceability: Data model → requirements

| Rule | Where enforced |
|---|---|
| `FR-001` fields / no phone at registration | `User` validation + `RegisterCustomer` validator |
| `FR-002`, `FR-003` email verification then active+session | `EmailActionToken` (RegistrationVerification) + activation/session UoW |
| `FR-004` normalized unique email, pending update | Unique `NormalizedEmail` index + pending branch in `RegisterCustomer` |
| `FR-005` code properties / supersession / rate limit | `EmailActionToken` fields + Redis `rl:token` |
| `FR-006` delivery failure no activation | Token voiding + transaction handling + audit `EmailDeliveryFailed` |
| `FR-007` device-independent | Verification keyed by email + purpose, not browser |
| `FR-008`–`FR-011` two-step sign-in | `EmailActionToken(EmailSignIn)` only issued by `SignInEmailStep1` after password check; generic Step 1 errors |
| `FR-012`–`FR-017` Google | Identity external logins (`AspNetUserLogins`) + `SignInWithGoogle` via `UserManager`; `PasswordHash` nullable |
| `FR-018`–`FR-020` reset | `EmailActionToken(PasswordReset)` + full token/session invalidation on success |
| `FR-021`–`FR-026` sessions/access | `UserSession` + `SessionRefreshToken`; cookie JWT access + rotation |
| `FR-027` bilingual/responsive | UI/prototype (data model unaffected) |
| `FR-028` audit | `AuthenticationEvent` |
| `FR-029` phone guard | nullable `PhoneNumber` + `ICheckoutEligibilityGuard` |
| `BR-01` auth before purchase | `CustomerOnly` policy + checkout eligibility guard |
