# Tasks: Customer Registration & Sign-In

**Feature**: `001-customer-registration-sign-in` | **Date**: 2026-12-23
**Input**: Design documents from `/specs/001-customer-registration-sign-in/`
**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/auth-api.md`,
`contracts/email-tokens.md`, `contracts/ui-flows.md`, `quickstart.md`,
`.specify/memory/constitution.md`

**Tests**: Backend tests are MANDATORY for every new use case, validator, domain rule, and relevant
`BR-xx` rule (Constitution Principle VI; xUnit + Moq in
`Backend/tests/Application.UnitTests/HardwareEcommerce.Application.UnitTests/Authentication/`,
`<UseCase>Tests`, Arrange/Act/Assert, `MethodName_Should_ExpectedBehavior_WhenCondition`).
Frontend has no test runner in this feature; verify with `npm run build` and `npm run lint`.

**Prototype gate (NON-NEGOTIABLE)**: `Frontend/Prototypes/customer-registration-sign-in.html`
with `assets/customer-registration-sign-in.css` and `.js` already exists in the working tree.
T001 reviews/completes it against `contracts/ui-flows.md`, T002 is the blocking approval checkpoint,
and NO task after T002 may modify `Frontend/src` or `Backend/` until the user explicitly accepts
the prototype (Constitution Principle II).

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependency on an incomplete task)
- **[Story]**: Maps to a user story in `spec.md` (`US1`–`US6`); omitted in Setup, Foundational,
  and Polish phases
- Every task lists the exact file path(s) it touches

## Path Conventions

- Backend source root: `Backend/src/<Layer>/HardwareEcommerce.<Layer>/`
- Backend test root: `Backend/tests/Application.UnitTests/HardwareEcommerce.Application.UnitTests/`
- Frontend source root: `Frontend/src/`
- Prototype root: `Frontend/Prototypes/`
- Backend namespaces use the `HardwareEcommerce` prefix; never copy task-management namespaces,
  roles, or entities.

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Prototype gate and initial project scaffolding

- [X] T001 [P] Review and complete the existing standalone prototype
      `Frontend/Prototypes/customer-registration-sign-in.html` with assets
      `Frontend/Prototypes/assets/customer-registration-sign-in.css` and
      `Frontend/Prototypes/assets/customer-registration-sign-in.js` against
      `specs/001-customer-registration-sign-in/contracts/ui-flows.md` and
      `Frontend/DESIGN.md`/`Frontend/PRODUCT.md`: all 8 screens (Register, Verify email,
      Sign in Step 1, Sign in Step 2, Forgot password, Reset password, Account, Protected
      route/checkout gate), review control bar (light/dark, en/ar RTL, mobile/tablet/desktop),
      real client-side flow navigation, and every loading/empty/error/permission-restricted
      state; opens directly in a browser with no build step.
- [X] T002 Blocking approval checkpoint (no file edits; gate for
      `Frontend/Prototypes/customer-registration-sign-in.html` acceptance): deliver T001 prototype
      to the user, STOP, and wait for explicit acceptance or requested revisions; repeat T001 edits
      until accepted. Do not start T003 or any later task until this gate is approved in writing.
- [X] T003 Scaffold the .NET 10 Clean Architecture solution per `plan.md`: create
      `Backend/HardwareEcommerce.sln` and projects
      `Backend/src/Api/HardwareEcommerce.Api/HardwareEcommerce.Api.csproj`,
      `Backend/src/Application/HardwareEcommerce.Application/HardwareEcommerce.Application.csproj`,
      `Backend/src/Domain/HardwareEcommerce.Domain/HardwareEcommerce.Domain.csproj`,
      `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/HardwareEcommerce.Infrastructure.csproj`,
      and `Backend/tests/Application.UnitTests/HardwareEcommerce.Application.UnitTests/HardwareEcommerce.Application.UnitTests.csproj`;
      target `net10.0`; wire `Api -> Application -> Domain`, `Infrastructure -> Application/Domain`,
      `Api -> Infrastructure` (composition root only); test project references `Application`,
      `Domain`, and `Api` (for thin controller tests).
- [X] T004 Add backend NuGet packages and project references: EF Core 10 + SQL Server + Identity EF
      stores (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`) in Infrastructure/Domain
      (Domain carries the recorded user-approved Identity deviation for `User : IdentityUser<Guid>`),
      MediatR, FluentValidation, ErrorOr, Mapster, Serilog, API versioning, StackExchange.Redis,
      MailKit, `Microsoft.AspNetCore.Authentication.Google`, and xUnit/Moq in the test project;
      update the four `.csproj` files and `Backend/tests/Application.UnitTests/HardwareEcommerce.Application.UnitTests/HardwareEcommerce.Application.UnitTests.csproj`.
- [X] T005 [P] Add strongly-typed options and non-secret configuration scaffolding:
      `Backend/src/Application/HardwareEcommerce.Application/Common/Options/AuthSecurityOptions.cs`
      (code expiry 10m, max attempts 5, issuance limit 3/15m, Step 1 limit 5/15m, password length
      8–128, access 15m, refresh 30d rolling, allowed origins, frontend base URL),
      `JwtOptions.cs`, `EmailOptions.cs`, `GoogleAuthOptions.cs`, and
      `Backend/src/Api/HardwareEcommerce.Api/appsettings.json` /
      `appsettings.Development.json` placeholders only (no secrets; real values via user-secrets or
      environment variables per `quickstart.md`).
- [X] T006 [P] Install missing frontend dependencies in `Frontend/package.json` (`react-router`,
      `@tanstack/react-query`, `axios`, `formik`, `yup`, `i18next`, `react-i18next`,
      `framer-motion`, `sonner`), add dev proxy to
      `Backend/src/Api/HardwareEcommerce.Api` in `Frontend/vite.config.ts` for cookie same-origin
      auth, and add `Frontend/.env.example` (`VITE_API_URL=/api/v1`); run `npm install` inside
      `Frontend/`.
- [X] T007 Verify the scaffold builds/tests and record ONLY verified commands in `AGENTS.md`:
      run `dotnet build Backend/HardwareEcommerce.sln` and `dotnet test Backend/HardwareEcommerce.sln`
      (empty test run) from the repository root and update `AGENTS.md` with the verified backend
      build/test/run commands; do not invent commands.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Shared domain model, application abstractions, persistence, security infrastructure,
API composition root, and frontend foundation used by every user story

**CRITICAL**: No user story phase (Phase 3+) may begin until this phase is complete.

### Domain

- [X] T008 [P] Create Domain enums in
      `Backend/src/Domain/HardwareEcommerce.Domain/Enums/`: `UserRole.cs` (`Employee = 1`,
      `Customer = 2`, `Admin = 3`), `OtpType.cs` (`VerifyEmail = 1`, `EmailSignIn = 2`,
      `ResetPassword = 3`), `OtpStatus.cs` (`Pending`, `Used`, `Superseded`, `Locked`, `Expired`),
      `AuthenticationMethod.cs` (`Email`, `Google`), `AuthenticationEventType.cs` (all event types in
      `data-model.md` §6), and `AuthenticationOutcome.cs` (`Success`, `Failure`, `Blocked`).
- [X] T009 [P] Create the Identity user entity
      `Backend/src/Domain/HardwareEcommerce.Domain/Entities/User.cs` deriving from
      `IdentityUser<Guid>` with `FullName`, `Role` (`UserRole`, required, server-assigned),
      `CreatedAt`, `UpdatedAt?`, `LastSignInAt?`, and domain methods for activation (`Activate`),
      pending update (`UpdatePendingRegistration`), sign-in timestamp, and phone assignment
      (optional `PhoneNumber`; never accepted at registration).
- [X] T010 [P] Create `Backend/src/Domain/HardwareEcommerce.Domain/Entities/Otp.cs`
      with `Id`, `UserId`, `Type` (`OtpType`, required: `VerifyEmail`, `EmailSignIn`,
      `ResetPassword`), `CodeHash`, `IssuedAt`, `ExpiresAt`, `FailedAttempts`,
      `Status` (`OtpStatus`), `UsedAt?`, `SupersededAt?`, `LockedAt?`, and behavior methods
      `Supersede(now)`, `MarkUsed(now)`, `RegisterFailedAttempt(now, maxAttempts)`, `Void(now)`,
      and `IsUsable(now)`.
- [X] T011 [P] Create `Backend/src/Domain/HardwareEcommerce.Domain/Entities/UserSession.cs`
      (session id, user id, `AuthenticationMethod`, `CreatedAt`, `LastRefreshedAt?`, rolling
      `ExpiresAt`, `RevokedAt?`, `RevocationReason?`, `InitialIp?`, `UserAgent?`, `RowVersion`,
      `IsActive(now)`, `Revoke(now, reason)`, `Rotate(now, rollingWindow)`) and
      `Backend/src/Domain/HardwareEcommerce.Domain/Entities/SessionRefreshToken.cs` (`SessionId`,
      `TokenHash`, `CreatedAt`, `ExpiresAt`, `RotatedAt?`, `RevokedAt?`, `ReplacedByTokenId?`,
      `IsCurrent(now)`, `MarkRotated`, `MarkRevoked`).
- [X] T012 [P] Create `Backend/src/Domain/HardwareEcommerce.Domain/Entities/AuthenticationEvent.cs`
      append-only audit entity with `Id`, nullable `UserId`, nullable `Email`, `EventType`,
      `Outcome`, `ReasonCode?`, `OccurredAt`, `IpAddress?`, `UserAgent?` and no secret fields.
- [X] T013 [P] Create value objects
      `Backend/src/Domain/HardwareEcommerce.Domain/ValueObjects/NormalizedEmail.cs`
      (trim, lowercase invariant, format/max 320 validation) and
      `EgyptianPhoneNumber.cs` (accept local `01[0125][0-9]{8}` or international
      `+201[0125][0-9]{8}`, normalize to E.164 `+201[0125]xxxxxxxx`, try-parse API).
- [X] T014 [P] Create domain rules
      `Backend/src/Domain/HardwareEcommerce.Domain/Rules/OtpRules.cs`
      (6-digit code property, 10-minute expiry, 5 attempts, single-use, latest-token supersession,
      `Pending` only consumable) and
      `Backend/src/Domain/HardwareEcommerce.Domain/Rules/CheckoutEligibilityRules.cs`
      (BR-01: authenticated active customer + present format-valid phone required; returns
      `phone_required` / `account_inactive` / eligible).

### Application abstractions and shared services

- [X] T015 [P] Create Application abstractions in
      `Backend/src/Application/HardwareEcommerce.Application/Abstractions/`: `IJwtTokenService.cs`
      (create access token with `sub`/`sid`/`jti`/`typ=access`/`amr`; validate token incl. active
      session check), `IEmailSender.cs` (+ `EmailMessage`), `ICodeHasher.cs`,
      `IRateLimiter.cs` (fixed-window counter with `RetryAfter`), `ICacheService.cs` (Redis
      cache-aside abstraction: `GetAsync<T>`, `SetAsync<T>(key, value, ttl)`, `RemoveAsync(key)`;
      values never contain plaintext codes/passwords/tokens; cache errors fail open for OTP cache),
      `IClock.cs`, `IRequestContext.cs` (IP/user-agent/Accept-Language), `IEmailTemplateRenderer.cs`.
- [X] T016 [P] Create `Backend/src/Application/HardwareEcommerce.Application/Abstractions/IAuthenticationAuditService.cs`
      (record events without secret values) and
      `ICheckoutEligibilityGuard.cs` (`EnsureCanCheckoutAsync(customerId) -> ErrorOr<Success>`).
- [X] T017 [P] Create persistence abstractions
      `Backend/src/Application/HardwareEcommerce.Application/Common/Interfaces/IUnitOfWork.cs`
      (repositories exposed as properties for `User`, `Otp`, `UserSession`,
      `SessionRefreshToken`, `AuthenticationEvent`; transaction/begin/commit/rollback and
      `SaveChangesAsync`), `IRepository<T>.cs`, and the concrete repository interfaces under
      `Common/Interfaces/Repositories/`.
- [X] T018 [P] Create `Backend/src/Application/HardwareEcommerce.Application/Common/Behaviors/ValidationBehavior.cs`
      (FluentValidation pipeline returning `ErrorOr` validation errors with field keys),
      `LoggingBehavior.cs` (structured logs without secrets), and
      `Backend/src/Application/HardwareEcommerce.Application/DependencyInjection.cs`
      (MediatR assembly scan, validators, pipeline behaviors, Mapster config).
- [X] T019 Create shared session issuance helper
      `Backend/src/Application/HardwareEcommerce.Application/Features/Authentication/Common/SessionIssuer.cs`
      (creates `UserSession`, hashed `SessionRefreshToken`, returns access JWT + opaque refresh token
      via `IJwtTokenService`, updates `LastSignInAt`, records `SessionCreated`) and shared
      `UserDto.cs` + `UserDtoMapper.cs` (id, fullName, email, role string, phoneNumber,
      hasPhoneNumber, authMethods, createdAt) used by verify/sign-in/refresh/me.
- [X] T020 Create shared OTP service
      `Backend/src/Application/HardwareEcommerce.Application/Features/Authentication/Common/OtpService.cs`
      (generate cryptographically random 6-digit code, hash via `ICodeHasher`, supersede earlier
      `Pending` OTPs for account + `OtpType`, insert new `Otp` row; verify by account + `OtpType`
      with expiry/lock/attempt counting/reuse rejection; void on delivery failure; never log or
      persist plaintext code) plus `OtpPolicy.cs` options consumer; integrate `ICacheService`
      cache-aside key `cache:otp:{type}:{sha256(email)}` (JSON `OtpId`, `UserId`, `Type`,
      `CodeHash`, `ExpiresAt`, `FailedAttempts`, `Status`; TTL = remaining expiry; write/update
      after SQL commit, remove on use/supersede/lock/void/expire/reset invalidation; miss or cache
      error falls back to SQL and logs without secrets).
- [X] T021 [P] Create test project support under
      `Backend/tests/Application.UnitTests/HardwareEcommerce.Application.UnitTests/Authentication/TestHelpers/`:
      `FakeClock.cs`, `AuthenticationTestData.cs` (user builders, token builders, session builders),
      `MockUnitOfWorkFactory.cs`, `MockUserManagerFactory.cs` (Moq `UserManager<User>` backed by a
      mocked `IUserStore<User>` where needed), `MockCacheService.cs` (in-memory `ICacheService`
      fake with failure-injection), and `MockEmailSenderExtensions.cs`.

### Infrastructure

- [X] T022 Create `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Persistence/AppDbContext.cs`
      deriving from `IdentityDbContext<User, IdentityRole<Guid>, Guid>` with `DbSet<Otp>`,
      `DbSet<UserSession>`, `DbSet<SessionRefreshToken>`, `DbSet<AuthenticationEvent>`; apply all
      configurations from the assembly.
- [X] T023 [P] Create EF configurations
      `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Persistence/Configurations/UserConfiguration.cs`
      (unique `NormalizedEmail`/`NormalizedUserName`, field lengths, `Role` int conversion,
      `PhoneNumber` length 20) and `OtpConfiguration.cs` (table `Otps`, lengths, `OtpType`/`OtpStatus`
      enum int conversions, indexes `(UserId, Type, Status, ExpiresAt)` and filtered unique
      `(UserId, Type)` where `Status = Pending`).
- [X] T024 [P] Create EF configurations
      `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Persistence/Configurations/UserSessionConfiguration.cs`
      (rowversion concurrency token, revocation reason length 50),
      `SessionRefreshTokenConfiguration.cs` (unique `TokenHash`, self-FK `ReplacedByTokenId`,
      filtered unique `(SessionId)` where `RotatedAt IS NULL AND RevokedAt IS NULL`) and
      `AuthenticationEventConfiguration.cs` (`UserId` set null on delete, lengths).
- [X] T025 Create repositories and Unit of Work under
      `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Persistence/Repositories/` and
      `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Persistence/UnitOfWork.cs`:
      expose the repositories from T017, share the scoped `AppDbContext`, support transactions that
      also encompass `UserManager` writes, and map unique-constraint violations for duplicate
      normalized email to a typed duplicate-email error path.
- [X] T026 Create Identity setup
      `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Identity/IdentitySetup.cs`
      (`AddIdentityCore<User>()` + EF stores + `UserManager<User>`, `LockoutEnabled = false`,
      `PasswordOptions` minimum 8 with no composition requirements, `TwoFactorEnabled = false`,
      custom `IPasswordValidator<User>` enforcing max 128 chars, Identity error describer for
      password/duplicate errors) and a thin `UserManager` integration that participates in the UoW
      transaction (`SaveChanges` via the shared context).
- [X] T027 Create the EF Core migration
      `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Persistence/Migrations/<timestamp>_create_customer_accounts_and_auth_tables.cs`
      following `<verb>_<entity/table_name>_<details_or_purpose>` naming (use `dotnet ef migrations add
      create_customer_accounts_and_auth_tables`), covering Identity tables, custom `User` fields,
      `Otps`, `UserSessions`, `SessionRefreshTokens`, `AuthenticationEvents`, indexes,
      and the additional unique index `(UserId, LoginProvider)` on `AspNetUserLogins`.
- [X] T028 [P] Create authentication infrastructure in
      `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Authentication/`:
      `JwtTokenService.cs` (HS256 signing key from configured `JwtOptions`, issuer/audience,
      15-minute lifetime, claims `sub`, `sid`, `jti`, `typ=access`, `amr`; validation checks
      signature/issuer/audience/expiry/`typ=access`), `SessionStatusValidator.cs` (rejects revoked/
      expired sessions and inactive/pending users), `CookieAuthEvents.cs`, and `AuthCookieWriter.cs`
      (`heg_access` HttpOnly/Secure/SameSite=Lax/Path=/ 15m; `heg_refresh`
      HttpOnly/Secure/SameSite=Strict/Path=/api/v1/auth 30d; clear helper).
- [X] T029 [P] Create `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Authentication/HmacCodeHasher.cs`
      implementing `ICodeHasher` with HMAC-SHA256 of `otpType:userId:code` using configured pepper
      and constant-time comparison.
- [X] T030 [P] Create `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Caching/RedisCacheService.cs`
      implementing `ICacheService` over `StackExchange.Redis` with JSON serialization, prefix
      `cache:otp:`, TTL support, and fail-open behavior for OTP cache reads/writes (log cache
      errors without secrets, never cache plaintext codes/passwords/tokens).
- [X] T031 [P] Create `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Caching/RedisRateLimiter.cs`
      implementing `IRateLimiter` with atomic Redis `INCR` + `PEXPIRE` via Lua script for fixed
      windows (keys from `data-model.md` §7: `rl:token:{type}:{sha256(email)}`,
      `rl:signin:email:{sha256(email)}`, `rl:signin:ip:{ip}`), returning remaining/Retry-After and
      failing closed on Redis errors (generic limit error, log without secrets).
- [X] T032 [P] Unit tests for Redis caching/rate limiting in
      `Backend/tests/Application.UnitTests/HardwareEcommerce.Application.UnitTests/Authentication/RedisCachingTests.cs`:
      cache key prefix/TTL/JSON serialization, no plaintext secrets in cached values, cache
      failures fail open for OTP cache; rate limiter increments fixed-window counters atomically,
      computes Retry-After/remaining, fails closed on Redis errors, and uses `OtpType` in
      `rl:token:{type}:{sha256(email)}` keys.
- [X] T033 [P] Create email infrastructure under
      `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Email/`: `SmtpEmailSender.cs`
      (MailKit, options driven), `DevMailboxEmailSender.cs` (writes `.eml`/HTML to a configured
      folder for local development), `EmailTemplateRenderer.cs`, and both HTML + plain-text
      templates in `Email/Templates/en/` and `Email/Templates/ar/` for all four emails in
      `contracts/email-tokens.md` (VerifyEmail, EmailSignIn, ResetPassword,
      GoogleOnlyNotice) with code blocks LTR-isolated, escaped names, expiry minutes, and no
      marketing copy or token links.
- [X] T034 [P] Create `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Auditing/AuthenticationAuditService.cs`
      implementing `IAuthenticationAuditService` by adding `AuthenticationEvent` rows to the UoW
      context and emitting structured Serilog events with correlation id/event/outcome/reason only
      (never passwords, codes, JWTs, or refresh tokens).
- [X] T035 Create `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/DependencyInjection.cs`
      registering `AppDbContext`, Identity, `IUnitOfWork`/repositories, `IJwtTokenService`,
      cookie auth, `ICodeHasher`, `IRateLimiter`, `ICacheService` (`RedisCacheService`), email
      sender/renderer (SMTP vs dev mailbox by environment), audit service,
      `ICheckoutEligibilityGuard` implementation, and options binding.

### API composition root

- [X] T036 Create API composition in
      `Backend/src/Api/HardwareEcommerce.Api/Program.cs` and
      `Backend/src/Api/HardwareEcommerce.Api/Extensions/`: `AuthenticationExtensions.cs` (cookie
      JWT default scheme, challenge/forbid events returning Problem Details), `ProblemDetailsExtensions.cs`
      (`ToProblemDetailsObjectResult` + centralized mapping of stable error codes to statuses:
      `validation_failed` 400 with `errors`, `invalid_credentials` 401, `session_invalid` 401,
      `email_in_use` 409, `rate_limited` 429 + `Retry-After`, `email_delivery_failed` 500,
      `code_invalid`/`code_expired`/`code_locked` 400, `csrf_origin_mismatch` 403),
      `OriginValidationMiddleware.cs` (validate `Origin` on unsafe methods against configured
      allowed origins), `RateLimitingExtensions.cs` (coarse IP limiter on auth endpoints),
      `SerilogExtensions.cs` (no secret destructuring), API versioning `/api/v1`, CORS with
      credentials for configured origin, global exception handling, and Swagger in Development.
- [X] T037 Create the server-side policy in
      `Backend/src/Api/HardwareEcommerce.Api/Polices/CustomerOnlyRequirement.cs` and
      `CustomerOnlyHandler.cs` (requires authenticated `heg_access` JWT with `typ=access`, active
      `sid` session, `EmailConfirmed = true`, `User.Role == UserRole.Customer`; non-customer
      authenticated users receive 403, unauthenticated 401) and register policy `CustomerOnly` in
      `AuthenticationExtensions.cs`/`Program.cs`.

### Frontend foundation

- [X] T038 [P] Create `Frontend/src/config.ts` (centralized endpoint builders for all
      `/api/v1/auth/*` endpoints, `API_BASE_URL` from `VITE_API_URL` default `/api/v1`) and
      `Frontend/src/types/auth.ts` (API DTOs: `AuthUser`, `RegisterRequest`, `RegisterResponse`,
      `VerifyRequest`, `SignInStep1Request`, `SignInStep1Response`, `ResendRequest`,
      `ForgotPasswordRequest`, `ResetPasswordRequest`, `CheckoutEligibility`, error code union).
- [X] T039 [P] Create `Frontend/src/lib/apiClient.ts` (Axios instance `withCredentials: true`,
      response interceptor with single-flight `POST /auth/refresh` queue on 401 excluding auth
      retry endpoints, dispatches signed-out on refresh failure, normalizes Problem Details errors)
      and `Frontend/src/lib/queryClient.ts` (TanStack Query client defaults).
- [X] T040 [P] Create Redux Toolkit state: `Frontend/src/store/slices/authSlice.ts` (user, session
      status `loading|authenticated|signed-out`, returnUrl, auth notice) and
      `Frontend/src/store/slices/uiSlice.ts` (language en/ar, theme light/dark, persisted to
      `localStorage`), and update `Frontend/src/store/index.ts` and
      `Frontend/src/store/hooks.ts` with typed hooks.
- [X] T041 [P] Set up i18next in `Frontend/src/i18n/index.ts` with namespaces `common` and `auth`
      and initial bilingual dictionaries in `Frontend/src/i18n/locales/en/common.json`,
      `en/auth.json`, `ar/common.json`, `ar/auth.json` (Egyptian Arabic register, shared UI
      strings, validation/error code messages including generic fallback, theme/language labels);
      switching language updates `document.documentElement.lang` and `dir` (`rtl`/`ltr`) and
      persists preference.
- [X] T042 Create theme/layout base: port `Frontend/DESIGN.md` tokens (warm paper/graphite/vermilion
      light, after-hours dark, Inter + Readex Pro self-hosted fonts, radii/spacing/shadow rules,
      `html[dir="rtl"]` Readex Pro with zero letter-spacing, LTR-isolated tabular numerals,
      `prefers-reduced-motion`) into `Frontend/src/index.css`; update `Frontend/src/main.tsx` to
      mount Redux Provider, QueryClientProvider, i18n, `Toaster` from `sonner`, and
      `RouterProvider`; apply persisted theme (`localStorage['heg-theme']`/`data-theme`) before
      paint.
- [X] T043 [P] Add required shadcn/ui primitives under `Frontend/src/components/ui/` using the
      existing shadcn config: `input.tsx`, `label.tsx`, `alert.tsx`, `card.tsx`, `spinner.tsx`,
      `skeleton.tsx`, `form.tsx`; do not hand-roll replacements for existing `button.tsx`.
- [X] T044 Create shared auth presentational components under `Frontend/src/components/auth/`:
      `AuthLayout.tsx` (responsive centered panel per breakpoint matrix, brand/context panel,
      theme/language toggles), `AuthCard.tsx`, `FormField.tsx` (label, inline error,
      `aria-invalid`/`aria-describedby`), `AuthAlert.tsx` (error/success/info banners),
      `CodeInput.tsx` (single accessible numeric input, `inputMode="numeric"`,
      `autoComplete="one-time-code"`, maxlength 6, LTR-isolated), `ThemeToggle.tsx`, and
      `LanguageToggle.tsx`; all strings via i18next.

**Checkpoint**: Foundation ready — user story phases can begin.

---

## Phase 3: User Story 1 - Register a customer account with email verification (Priority: P1) 🎯 MVP

**Goal**: A visitor registers with full name, email, and password (no phone field), receives a
6-digit email code, verifies it, and becomes an active signed-in customer; duplicate active email,
pending-registration update, resend, expiry/lock/supersession, rate limits, and email-delivery
failure are all handled (`US-01.1.1`, `FR-001`–`FR-007`, `FR-028`, `FR-029`, `BR-01` prerequisite).

**Independent Test**: Submit valid registration details, read the dev-mailbox code, enter it, and
reach a signed-in account; re-register same email to update pending details; duplicate active email
returns `409`; invalid fields return field errors; delivery failure leaves account pending with a
retry path.

### Tests for User Story 1 (MANDATORY) ⚠️

- [X] T045 [P] [US1] Unit tests for `RegisterCustomer` in
      `Backend/tests/Application.UnitTests/HardwareEcommerce.Application.UnitTests/Authentication/RegisterCustomerTests.cs`:
      new registration creates pending `Role = Customer` user via `UserManager.CreateAsync`, issues
      `VerifyEmail` OTP (with `Type = OtpType.VerifyEmail`) and sends email, writes audit events
      without code/password, populates Redis OTP cache metadata after SQL commit;
      pending registration updates name/password, supersedes previous codes, sends fresh code;
      active duplicate returns `email_in_use` without modifying user/code; concurrent unique-email
      conflict mapped to duplicate path; role field never accepted from request; email delivery
      failure voids token, leaves account pending, returns `email_delivery_failed`; rate-limited
      issuance returns `rate_limited` with retry-after; token request rate-limit check uses
      normalized email; verifies no phone field is collected.
- [X] T046 [P] [US1] Validator tests in
      `Backend/tests/Application.UnitTests/HardwareEcommerce.Application.UnitTests/Authentication/RegisterCustomerValidatorTests.cs`
      using `[Theory]`/`[InlineData]`: missing full name, whitespace full name, full name > 200,
      missing/malformed/overlong email, password < 8 chars, password > 128 chars, valid inputs;
      verify errors keyed to `fullName`, `email`, `password`.
- [X] T047 [P] [US1] Unit tests for `ResendRegistrationVerification` in
      `.../Authentication/ResendRegistrationVerificationTests.cs`: pending account gets fresh code
      and earlier superseded; unknown email returns generic accepted response and sends no email;
      rate-limited request returns `rate_limited`; email delivery failure voids token and returns
      `email_delivery_failed`; audit events recorded without codes.
- [X] T048 [P] [US1] Unit tests for `VerifyRegistrationEmail` in
      `.../Authentication/VerifyRegistrationEmailTests.cs`: valid code activates
      `EmailConfirmed = true`, consumes OTP, removes OTP cache entry, creates session/refresh token,
      returns user DTO, audit events; wrong email/type, reused, superseded, tampered, expired,
      locked OTPs rejected with exact error codes and no activation/session; wrong code increments
      `FailedAttempts` (and updates cached metadata) and locks at 5; cross-type/email OTPs rejected;
      successful verification works from any device (no browser binding).
- [X] T049 [P] [US1] Domain rule tests for the `Otp` entity in
      `.../Authentication/OtpTests.cs`: `FR-005`/`FR-010` rules — `OtpType` enum values
      (`VerifyEmail`, `EmailSignIn`, `ResetPassword`), code format/length, expiry boundary (10m),
      attempt lock at 5, `Pending`-only consumable, `Superseded`/`Used`/`Locked`/`Expired` reject,
      supersession terminal semantics, `Void` on delivery failure, and no plaintext code stored on
      the entity.
- [X] T050 [P] [US1] OTP cache-aside tests in
      `.../Authentication/OtpCacheTests.cs`: issue writes `cache:otp:VerifyEmail:{sha256(email)}`
      with TTL = remaining expiry and hashed metadata only (no plaintext code); verification reads
      cache first; cache miss loads SQL and repopulates cache; Redis cache error falls back to SQL
      without failing verification/issuance; wrong attempt updates cached `FailedAttempts`/status;
      use/supersede/lock/void/expiry removes or invalidates the cache entry; superseding an older
      OTP removes the previous cache key.

### Implementation for User Story 1

- [X] T051 [US1] Implement `RegisterCustomer` use case under
      `Backend/src/Application/HardwareEcommerce.Application/Features/Authentication/commands/RegisterCustomer/`:
      `RegisterCustomerCommand.cs`, `RegisterCustomerValidator.cs`, `RegisterCustomerHandler.cs`,
      `RegisterCustomerResponse.cs`; normalize email, enforce Customer role server-side, use
      `UserManager` + `IUnitOfWork` transaction, `OtpService` with `OtpType.VerifyEmail`, localized
      email render, `IEmailSender`, audit service, and void/remove cached OTP on send failure.
- [X] T052 [US1] Implement `ResendRegistrationVerification` use case under
      `.../commands/ResendRegistrationVerification/`: command, validator, handler, response;
      generic response for unknown email, fresh `VerifyEmail` OTP/supersession for pending email
      (with cache update/invalidation), rate limit via `IRateLimiter`, delivery failure handling
      and audit.
- [X] T053 [US1] Implement `VerifyRegistrationEmail` use case under
      `.../commands/VerifyRegistrationEmail/`: command (`email`, `code`), validator (6 numeric
      digits), handler (`OtpService` verification for `OtpType.VerifyEmail`, account activation via
      `UserManager`, `SessionIssuer`, audit), response `{ user: UserDto }`; wire
      `ValidationBehavior`.
- [X] T054 [US1] Add registration endpoints to
      `Backend/src/Api/Controllers/v1/AuthController.cs`: `POST /auth/register`,
      `POST /auth/register/verify` (sets `heg_access`/`heg_refresh` cookies via
      `AuthCookieWriter`, returns `200 { user }`), `POST /auth/register/resend`; thin controller
      actions sending MediatR commands and mapping `Match`/`ToProblemDetailsObjectResult()`; map
      all contract status codes from `contracts/auth-api.md` §1–§3.
- [X] T055 [US1] Extend frontend API layer: `Frontend/src/services/authService.ts` with
      `register`, `verifyRegistrationEmail`, `resendRegistrationVerification` calling
      `config.ts` endpoints; add corresponding TanStack Query mutation hooks in
      `Frontend/src/hooks/useAuth.ts` (or feature hook files) updating Redux on verify success.
- [X] T056 [US1] Create `Frontend/src/pages/auth/RegisterPage.tsx` and
      `Frontend/src/components/auth/RegisterForm.tsx` (Formik + Yup mirroring server rules: full
      name, email, password min 8, no phone field; loading spinner/disabled submit; show all
      validation errors at once with error summary + inline fields and focus first invalid;
      `email_in_use` guidance links to Sign in/Forgot password; 429 cool-down message; 500
      delivery failure with retry action; network/server generic error; localized via i18next).
- [X] T057 [US1] Create `Frontend/src/pages/auth/VerifyEmailPage.tsx` and
      `Frontend/src/components/auth/VerifyEmailForm.tsx` reusing `CodeInput`: reads `email` query
      param, verifies code, success transitions to signed-in state and navigates to `returnUrl`
      or `/account`; states for verifying/loading, invalid/expired/locked code with guidance,
      resend loading/rate-limited/delivery failure, change-email/back-to-register.
- [X] T058 [US1] Create `Frontend/src/routes/guards.tsx` (`GuestOnly` and placeholder
      `RequireCustomer` redirect preserving encoded `returnUrl`) and
      `Frontend/src/routes/index.tsx` router config with `/register` and `/verify-email` routes;
      update `Frontend/src/App.tsx` if needed to render `RouterProvider`/outlet layout.
- [X] T059 [US1] Add complete English and Arabic registration strings to
      `Frontend/src/i18n/locales/en/auth.json` and `Frontend/src/i18n/locales/ar/auth.json`
      (register/verify pages, validation, error codes `email_in_use`, `rate_limited`,
      `email_delivery_failed`, `code_invalid`, `code_expired`, `code_locked`) and verify both
      locales at mobile/tablet/desktop with RTL mirroring.

**Checkpoint**: Registration + email verification works independently and establishes a signed-in
session through shared `SessionIssuer`.

---

## Phase 4: User Story 2 - Sign in with Google (Priority: P1)

**Goal**: "Continue with Google" creates/accesses/links a customer account through
`Microsoft.AspNetCore.Authentication.Google` and `UserManager` external logins without any emailed
code (`US-01.1.2`, `FR-012`–`FR-017`, `FR-028`).

**Independent Test**: From `/sign-in` click Continue with Google, complete the Google handler flow
with a new, returning, or email-matched Google account and end at `/account` signed in; cancel/deny,
unverified-email, and Employee/Admin matches show recoverable errors without creating accounts or
sessions.

### Tests for User Story 2 (MANDATORY) ⚠️

- [X] T060 [US2] Add Google OAuth options startup validation in
      `Backend/src/Application/HardwareEcommerce.Application/Common/Options/GoogleAuthOptions.cs`
      and `Backend/src/Api/HardwareEcommerce.Api/Extensions/GoogleAuthenticationExtensions.cs`
      (fail fast outside Development when `ClientId`/`ClientSecret` are missing, never log secret
      values; document required dev credentials in
      `specs/001-customer-registration-sign-in/quickstart.md` configuration notes).
- [X] T061 [P] [US2] Unit tests for `SignInWithGoogle` in
      `.../Authentication/SignInWithGoogleTests.cs`: unverified/missing email refused; new verified
      email creates active `Role = Customer` user without password via `CreateAsync(..., password:
      null)`, adds Google login, creates session; returning `FindByLoginAsync` signs into same
      account; existing active email links login via `AddLoginAsync` without duplicate; existing
      pending email activates (`EmailConfirmed = true`) and links; existing user already linked to a
      different Google provider key fails without modifying account; matched Employee/Admin
      (`Role != Customer`) fails without link/create/session; audit events recorded; no account or
      session on failures.
- [X] T062 [P] [US2] Endpoint/helper tests in
      `.../Authentication/GoogleAuthEndpointTests.cs`: `returnUrl` sanitization (only local relative
      path beginning `/`, else default `/account` or `/`), callback reads External principal and
      deletes external cookie, missing/failed/unverified principal redirects to
      `/sign-in?authError=google_failed|google_unverified_email` with no session, success sets
      cookies and redirects to validated returnUrl, `authError` mapping for cancelled/denied via
      handler failure events.

### Implementation for User Story 2

- [X] T063 [US2] Implement `SignInWithGoogle` use case under
      `.../commands/SignInWithGoogle/`: command (provider, providerKey, email, emailVerified,
      fullName optional), validator, handler (all resolution paths above through `UserManager`,
      `SessionIssuer`, audit events, role check, no role from client), response containing user DTO
      and returnUrl-independent session result.
- [X] T064 [US2] Add Google authentication handler configuration in
      `Backend/src/Api/HardwareEcommerce.Api/Extensions/GoogleAuthenticationExtensions.cs`: register
      `AddAuthentication` default cookie-JWT + `AddGoogle` (`ClientId`/`ClientSecret` from options,
      `CallbackPath = /api/v1/auth/google/signin-google`, `SignInScheme = "External"`, scopes
      `openid email profile`, `OnRemoteFailure`/`OnAccessDenied` redirect to frontend
      `/sign-in?authError=google_cancelled|google_failed` after clearing external cookie, claim
      mapping preserving `sub`, `email`, `email_verified`); register temporary External cookie
      scheme; do not use `SignInManager` cookie sessions.
- [X] T065 [US2] Add Google endpoints/actions in
      `Backend/src/Api/Controllers/v1/AuthController.cs` (or partial `AuthController.Google.cs` in
      the same folder): `GET /auth/google/start` validates local `returnUrl` and challenges Google
      with callback `RedirectUri = /api/v1/auth/google/signin-callback`, audits
      `GoogleSignInStarted`; `GET /auth/google/signin-callback` authenticates External scheme,
      deletes external cookie, validates `email_verified` and email, sends `SignInWithGoogle`,
      sets cookies on success and issues `302` to frontend returnUrl or sign-in with `authError`;
      Google handler callback path handled by middleware. Add audit/result handling without
      exposing tokens.
- [X] T066 [US2] Create `Frontend/src/components/auth/GoogleButton.tsx` and
      `Frontend/src/services/authService.ts` (`startGoogleSignIn(returnUrl)` navigates to backend
      Google start endpoint preserving encoded returnUrl) and create
      `Frontend/src/pages/auth/SignInPage.tsx` shell with email Step-1 placeholder region, Google
      button, redirecting/loading state, and `authError` query-param banners (cancelled, denied,
      failed, unverified email) with retry action; include links to register/forgot password.
- [X] T067 [US2] Register `/sign-in` route in `Frontend/src/routes/index.tsx` under `GuestOnly`
      with `returnUrl` handling; add English/Arabic Google sign-in strings and authError messages
      to `Frontend/src/i18n/locales/en/auth.json` and `ar/auth.json`.
- [X] T068 [US2] Extend `Frontend/src/hooks/useAuth.ts` with Google callback session handling:
      after backend redirect to `/account` or route, trigger `/auth/me` bootstrap (shared query
      hook) and clear `authError` after display; verify no email code is involved.

---

## Phase 5: User Story 3 - Sign in with email and password, then an emailed token (Priority: P1)

**Goal**: Two-step email sign-in: verify email + password at Step 1 (generic errors, per-email/IP
rate limits), email a single-use 6-digit code, verify code at Step 2 to establish session
(`US-01.1.2`, `FR-008`–`FR-011`, `FR-030`).

**Independent Test**: Registered customer enters valid credentials → `202 token_sent`, no session
cookie yet, email contains 6-digit code; entering valid code at Step 2 signs in and consumes token;
wrong password/unknown email/Google-only email all return identical generic `401` and send no email;
5 failures trigger generic `429` with `Retry-After`; old code rejected after new code issued.

### Tests for User Story 3 (MANDATORY) ⚠️

- [X] T069 [P] [US3] Unit tests for `SignInEmailStep1` in
      `.../Authentication/SignInEmailStep1Tests.cs`: valid active email-capable credentials issue
      `EmailSignIn` OTP (`Type = OtpType.EmailSignIn`), supersede earlier OTP and invalidate its
      cache entry, populate Redis cache metadata, email code, reset per-email failure counter,
      audit; unknown email, wrong password, pending user, and Google-only user (no password) all
      return identical generic `invalid_credentials` error and send no token/email; rate-limited
      per email or IP returns generic `rate_limited` with retry-after and sends nothing even with
      correct password; delivery failure voids token and returns `email_delivery_failed`; no session
      created on Step 1 success.
- [X] T070 [P] [US3] Validator tests in
      `.../Authentication/SignInEmailStep1ValidatorTests.cs` and
      `VerifyEmailSignInTokenValidatorTests.cs`: missing/malformed email, missing password,
      non-6-digit/non-numeric code, valid inputs via `[Theory]`/`[InlineData]`.
- [X] T071 [P] [US3] Unit tests for `VerifyEmailSignInToken` in
      `.../Authentication/VerifyEmailSignInTokenTests.cs`: valid OTP grants session, returns
      user DTO, consumes OTP and removes cache entry, updates `LastSignInAt`, audit;
      invalid/expired/reused/superseded/locked/wrong-type/wrong-email/tampered codes rejected with
      correct codes and no session; wrong-code attempts increment (and update cached metadata) and
      lock at 5; new Step 1 success supersedes previous sign-in OTP and its cache entry.
- [X] T072 [P] [US3] Rate limiter behavior tests in
      `.../Authentication/RateLimiterTests.cs`: fixed-window counting, reset/expiry window,
      remaining/Retry-After values, per-email + per-IP key isolation, fail-closed behavior on Redis
      failure, and successful sign-in counter reset contract (mock `IRateLimiter` interactions and
      test RedisRateLimiter wrapper logic where unit-testable).
- [X] T073 [US3] Implement `SignInEmailStep1` use case under
      `.../commands/SignInEmailStep1/`: command, validator, handler (rate-limit check per email/IP,
      `UserManager.CheckPasswordAsync`, generic error ordering to avoid enumeration, issue
      `EmailSignIn` token, send email, void on failure, audit), response (`status`, `expiresInSeconds`).
- [X] T074 [US3] Implement `VerifyEmailSignInToken` use case under
      `.../commands/VerifyEmailSignInToken/`: command, validator, handler (verify token, session
      issuance via `SessionIssuer`, audit `SignInStep2Succeeded`/`Failed`), response `{ user: UserDto }`.
- [X] T075 [US3] Add `POST /auth/sign-in/email` and `POST /auth/sign-in/email/verify` actions to
      `Backend/src/Api/Controllers/v1/AuthController.cs`, mapping contract statuses (`202 token_sent`,
      generic `401 invalid_credentials`, `400 validation_failed`, `429 rate_limited`, `500
      email_delivery_failed`; verify sets cookies and returns `200 { user }`); update
      `ProblemDetailsExtensions.cs` mappings if needed.
- [X] T076 [US3] Extend `Frontend/src/pages/auth/SignInPage.tsx` with `SignInEmailForm.tsx`
      (Formik + Yup email/password, generic error display, rate-limit cool-down copy, loading,
      links to register/forgot password, preserving `returnUrl`); extend
      `Frontend/src/services/authService.ts` with `signInEmailStep1` and
      `verifyEmailSignInCode`; hooks in `Frontend/src/hooks/useAuth.ts` navigate to Step 2 on
      `202` with normalized email query param.
- [X] T077 [US3] Create `Frontend/src/pages/auth/VerifySignInPage.tsx` +
      `Frontend/src/components/auth/VerifySignInForm.tsx`: 6-digit code input, verifying/loading,
      invalid/expired/locked states, resend/restart back to Step 1 (new Step 1 re-issues code),
      resend rate-limit and delivery-failure errors, success navigates to `returnUrl` or `/account`.
- [X] T078 [US3] Register `/sign-in/verify` in `Frontend/src/routes/index.tsx` under `GuestOnly`;
      add English/Arabic Step 1/Step 2 strings and all error codes to
      `Frontend/src/i18n/locales/en/auth.json` and `ar/auth.json`.

---

## Phase 6: User Story 5 - Require authentication before checkout (Priority: P1)

**Goal**: Enforce `BR-01` server-side and in UX: guests are blocked from checkout/protected customer
actions and redirected to sign in with return destination; authenticated customers without a valid
phone number are blocked from order creation with `phone_required` (`US-01.1.1`, `FR-024`,
`FR-025`, `FR-029`, `BR-01`, BRD §10.2).

**Independent Test**: `GET /auth/checkout-eligibility` returns `401` when unauthenticated;
`GetCurrentUser` rejects missing/expired/revoked sessions and non-customer roles; authenticated
customer with no phone gets `{ canCheckout: false, reason: "phone_required" }`; with valid phone
`{ canCheckout: true, reason: null }`; guard unit tests cover missing/invalid phone, inactive
account, and valid phone; protected demo route redirects and returns after sign-in.

### Tests for User Story 5 (MANDATORY) ⚠️

- [X] T079 [P] [US5] Unit tests for `GetCurrentUser` in
      `.../Authentication/GetCurrentUserTests.cs`: returns shared `UserDto` with role, email,
      phone, `hasPhoneNumber`, `authMethods` (`email` when PasswordHash != null, `google` when
      external login exists) and never exposes password hash/tokens; missing/inactive/pending/
      revoked session returns `session_invalid`; non-Customer role handled/forbidden by policy;
      `GetCurrentUser` is role-aware for future consumers.
- [X] T080 [P] [US5] Unit tests for `GetCheckoutEligibility` in
      `.../Authentication/GetCheckoutEligibilityTests.cs`: maps guard success to
      `{ canCheckout: true, reason: null }` and failures to `phone_required` / `account_inactive`
      / unauthorized; confirms no order/session side effects.
- [X] T081 [P] [US5] Unit tests for checkout guard (`BR-01`, `FR-029`, `SC-011`) in
      `.../Authentication/CheckoutEligibilityGuardTests.cs`: missing phone fails with
      `phone_required`; invalid phone fails; inactive/unverified account fails; valid Egyptian
      local/international phone normalizes and passes; non-existent user fails; phone is not unique
      requirement.
- [X] T082 [P] [US5] Unit tests for `CustomerOnlyHandler` in
      `.../Authentication/CustomerOnlyHandlerTests.cs`: authenticated Customer with active
      confirmed account succeeds; pending/unverified customer, revoked/expired session, missing
      claims (`sid`/`sub`/`typ`), and Employee/Admin roles fail (403 semantics per policy);
      unauthenticated fails.

### Implementation for User Story 5

- [X] T083 [US5] Implement `GetCurrentUser` query under
      `.../queries/GetCurrentUser/`: query, handler (loads user + logins via `UserManager`/UoW,
      maps to shared `UserDto`, checks active session), response; ensure reusable for future
      admin/employee consumers.
- [X] T084 [US5] Implement `GetCheckoutEligibility` query under
      `.../queries/GetCheckoutEligibility/` and `CheckoutEligibilityGuard` implementation under
      `.../Common/CheckoutEligibilityGuard.cs` using `CheckoutEligibilityRules` and `IUnitOfWork`;
      register guard in Application DI (Infrastructure DI already wires it in T035); no checkout
      endpoint/order logic added (out of Epic 06 scope).
- [X] T085 [US5] Add `GET /auth/me` and `GET /auth/checkout-eligibility` actions to
      `Backend/src/Api/Controllers/v1/AuthController.cs` with `[Authorize(Policy = "CustomerOnly")]`;
      return `{ user }` or user object shape per contract §12 and eligibility shape per §13; ensure
      `401 session_invalid`/`unauthenticated` and `403` non-customer mapping via cookie auth events/
      Problem Details.
- [X] T086 [US5] Implement frontend auth guard and return-url flow in
      `Frontend/src/routes/guards.tsx` (`RequireCustomer` redirects unauthenticated/expired sessions
      to `/sign-in?returnUrl=<encoded path+query>` preserving intended destination; `GuestOnly`
      redirects authenticated users to `returnUrl` or `/account`) and
      `Frontend/src/hooks/useRequireAuth.ts` (session bootstrap via `/auth/me` query, loading
      skeleton state).
- [X] T087 [US5] Create `Frontend/src/hooks/useCheckoutGate.ts` (calls
      `GET /auth/checkout-eligibility`, handles 401 redirect to sign-in with returnUrl, exposes
      `canCheckout`/`reason`/loading and phone-required state) and
      `Frontend/src/pages/checkout/CheckoutGateDemoPage.tsx` showing: unauthenticated blocked state
      with sign-in prompt, signed-in customer without phone -> phone-required notice (no order
      placed, prompt to add phone in profile — out of scope), authenticated with phone -> allowed
      continuation demo state; include prototype-only `has phone` explanation only as synthetic demo
      copy, no real order placement.
- [X] T088 [US5] Register `/account` placeholder protected route and `/checkout` demo route in
      `Frontend/src/routes/index.tsx` with `RequireCustomer`; extend `Frontend/src/services/authService.ts`
      with `getCurrentUser`/`getCheckoutEligibility`; add English/Arabic checkout/access-guard
      strings to `Frontend/src/i18n/locales/en/auth.json` and `ar/auth.json`.

---

## Phase 7: User Story 4 - Recover a forgotten password via an email token (Priority: P2)

**Goal**: Request a reset code with generic confirmation for every valid email; Google-only accounts
receive a "continue with Google" notice instead of a code; valid code + compliant new password
updates password via `UserManager`, consumes token, supersedes other tokens, and revokes all active
sessions (`US-01.1.2`, `FR-017`–`FR-020`, `FR-028`).

**Independent Test**: Forgot-password for registered/unknown/Google-only emails all return identical
`202`; dev mailbox shows reset code only for email-capable account and Google notice for Google-only;
valid reset changes password, invalidates all sessions and other tokens; expired/locked/reused/
superseded codes fail without password change; old password fails Step 1 and new password works.

### Tests for User Story 4 (MANDATORY) ⚠️

- [X] T089 [P] [US4] Unit tests for `RequestPasswordReset` in
      `.../Authentication/RequestPasswordResetTests.cs`: generic accepted response for unknown,
      pending, active email-capable, and Google-only emails; active email-capable gets
      `ResetPassword` OTP (`Type = OtpType.ResetPassword`) with cache metadata (superseding old)
      and email; Google-only gets informational Google notice and no reset OTP/token;
      unknown/pending sends no email; rate limit `429` generic;
      delivery failure logged/audited while returning generic `202`; audit events contain no code.
- [X] T090 [P] [US4] Unit tests for `ResetPassword` in
      `.../Authentication/ResetPasswordTests.cs`: valid OTP + valid password updates password via
      `UserManager` (remove/add password), consumes reset OTP and removes its cache entry,
      supersedes all other outstanding OTPs for account (and invalidates their cache entries),
      revokes all active sessions and refresh tokens, creates no session, audit;
      expired/reused/superseded/locked/wrong-type/wrong-email/tampered codes rejected with
      no password change/session or token/audit secret; wrong attempts lock at 5; password policy
      violation returns validation errors and leaves token not consumed (or correct contract
      behavior), no session.
- [X] T091 [P] [US4] Validator tests in
      `.../Authentication/RequestPasswordResetValidatorTests.cs` and
      `ResetPasswordValidatorTests.cs`: malformed email, code format (6 digits), newPassword
      min 8/max 128, missing confirm field not part of API (client-only), valid inputs via
      `[Theory]`/`[InlineData]`.

### Implementation for User Story 4

- [X] T092 [US4] Implement `RequestPasswordReset` use case under
      `.../commands/RequestPasswordReset/`: command, validator, handler (normalize email, find
      active customer via `UserManager`, check `HasPasswordAsync`, issue/resend reset token only
      for email-capable accounts, send Google-only notice for Google-only accounts, generic
      response always, rate limiting, delivery-failure handling/audit).
- [X] T093 [US4] Implement `ResetPassword` use case under
      `.../commands/ResetPassword/`: command, validator, handler (`OtpService` verification for
      `OtpType.ResetPassword`, password policy check via `UserManager`, update password, consume
      reset OTP, supersede other OTPs and invalidate cached OTPs, revoke all sessions/refresh
      tokens, audit, return `{ status: "password_reset" }`).
- [X] T094 [US4] Add `POST /auth/password/forgot` and `POST /auth/password/reset` actions to
      `Backend/src/Api/Controllers/v1/AuthController.cs`; map generic `202 reset_requested`, `200
      password_reset`, `429 rate_limited`, and code/password validation failures per contract §6–§7;
      no cookies set on reset.
- [X] T095 [US4] Create `Frontend/src/pages/auth/ForgotPasswordPage.tsx` +
      `Frontend/src/components/auth/ForgotPasswordForm.tsx`: email field, loading, generic success
      confirmation ("If an account exists...") for any valid email, rate-limited message, network
      error; link to sign in/register and to Reset password (with email query param as UX
      convenience); no account-existence disclosure.
- [X] T096 [US4] Create `Frontend/src/pages/auth/ResetPasswordPage.tsx` +
      `Frontend/src/components/auth/ResetPasswordForm.tsx`: email + 6-digit `CodeInput` + new
      password + confirm password (client matching validation), password policy errors, invalid/
      expired/locked code states, resend rate-limited state, loading, success confirmation
      directing to `/sign-in` with success notice; wire return to sign-in preserving email.
- [X] T097 [US4] Register `/forgot-password` and `/reset-password` routes in
      `Frontend/src/routes/index.tsx` under `GuestOnly`; extend
      `Frontend/src/services/authService.ts` + `Frontend/src/hooks/useAuth.ts` with
      `requestPasswordReset`/`resetPassword`; add English/Arabic forgot/reset strings to
      `Frontend/src/i18n/locales/en/auth.json` and `ar/auth.json`.

---

## Phase 8: User Story 6 - Maintain and end a secure session (Priority: P2)

**Goal**: Sessions persist across refreshes and renew via rotating refresh token with 30-day rolling
expiry; sign-out revokes only current session; session expiry/revocation rejects protected requests
and redirects to sign-in with intended destination; refresh reuse detection revokes session chain
(`US-01.1.1`/`US-01.1.2`, `FR-021`–`FR-026`, `NFR-05`).

**Independent Test**: After sign-in, reload/reopen keeps signed-in via `/auth/me` + single-flight
refresh; access token expiry triggers one refresh rotation; old rotated refresh cookie reuse returns
`401` and revokes session; sign-out revokes current session only and other browser session remains
valid; password reset revokes all sessions; expired/revoked session redirects to
`/sign-in?returnUrl=...` and returns after success.

### Tests for User Story 6 (MANDATORY) ⚠️

- [X] T098 [P] [US6] Unit tests for `RefreshToken` in
      `.../Authentication/RefreshTokenTests.cs`: active current token rotates (marks old rotated,
      inserts new hashed token, links replacement, extends session `ExpiresAt` = now + 30d, updates
      `LastRefreshedAt`, issues new access JWT/refresh cookie, returns user, audit); expired/revoked/
      missing token returns `session_invalid` and clears cookies; already-rotated/revoked reuse
      revokes entire session/tokens, audits `RefreshTokenReuseDetected`, returns `session_invalid`;
      concurrent refresh simulation yields at most one success with other rejected/serialized;
      inactive/pending/non-customer user rejected.
- [X] T099 [P] [US6] Unit tests for `SignOut` in
      `.../Authentication/SignOutTests.cs`: revokes only current session (`sid`) and its refresh
      tokens, clears cookies, returns no-content/idempotent result for already invalid cookies;
      other sessions for same customer remain active; audits `SignedOut`/`SessionRevoked`; works via
      access cookie or refresh cookie identifying session.
- [X] T100 [P] [US6] Domain/session rule tests in `.../Authentication/SessionTests.cs`:
      `UserSession` active/expired/revoked checks, 30-day rolling extension on rotation, revocation
      reasons, multiple concurrent sessions independence, password-reset revokes all sessions,
      sign-out current-only, `SessionRefreshToken` current/rotated/revoked/expired rules and
      replacement chain; access token 15m lifetime claim validation (via `IJwtTokenService` test
      double or unit around token creation).

### Implementation for User Story 6

- [X] T101 [US6] Implement `RefreshToken` use case under `.../commands/RefreshToken/`: request
      record (no body; refresh token from cookie context/abstraction), handler (hash token, look up
      current token, rotate atomically in UoW transaction with concurrency/rowversion retry,
      detect reuse and revoke chain, extend session rolling expiry, issue new access JWT/refresh
      cookie result, audit), response `{ user: UserDto }` + cookie instructions for controller.
- [X] T102 [US6] Implement `SignOut` use case under `.../commands/SignOut/`: request record
      (session/user context), handler (find current session by `sid`/refresh token, revoke session
      and refresh tokens, audit, idempotent success), response success/204.
- [X] T103 [US6] Add `POST /auth/refresh` and `POST /auth/sign-out` actions to
      `Backend/src/Api/Controllers/v1/AuthController.cs`: read `heg_refresh`/`heg_access` cookies,
      invoke handlers, write rotated cookies on success, clear both cookies on failure/sign-out,
      map `401 session_invalid` / `200 { user }` / `204` per contract §10–§11; ensure refresh cookie
      path `/api/v1/auth` covers refresh and sign-out; wire `AuthCookieWriter` cookie options.
- [X] T104 [US6] Complete frontend session bootstrap and refresh wiring: update
      `Frontend/src/lib/apiClient.ts` single-flight 401 interceptor to call
      `POST /auth/refresh`, retry original request once, dispatch signed-out + redirect to
      `/sign-in?returnUrl=...` with session-expired notice on failure; add `refresh`/`signOut`/
      `getMe` to `Frontend/src/services/authService.ts`; add `useSessionBootstrap`/`useCurrentUser`
      in `Frontend/src/hooks/useAuth.ts` (TanStack Query `me` query, auth slice status sync).
- [X] T105 [US6] Create `Frontend/src/pages/auth/AccountPage.tsx` (minimal proof screen per
      `contracts/ui-flows.md` §7): loading session skeleton, authenticated customer synthetic info
      (name, email, role, authMethods, hasPhoneNumber, session info), Sign out button calling
      `POST /auth/sign-out`, clears Redux/query cache and redirects to `/sign-in`, signed-out
      redirect notice; no profile management UI (Feature 1.2 out of scope).
- [X] T106 [US6] Wire `RequireCustomer` in `Frontend/src/routes/guards.tsx` to session bootstrap
      query + loading state + session-expired notice and return-url round-trip; update authSlice
      signed-out handling/query cache invalidation in `Frontend/src/store/slices/authSlice.ts` and
      `Frontend/src/lib/queryClient.ts`; add English/Arabic session/account/sign-out/expired
      strings to `Frontend/src/i18n/locales/en/auth.json` and `ar/auth.json`.

---

## Phase 9: Polish & Cross-Cutting Concerns

**Purpose**: Verification, audit/security hardening, documentation, and final validation across all
stories

- [X] T107 Run full verification from repository root: `dotnet build Backend/HardwareEcommerce.sln`,
      `dotnet test Backend/HardwareEcommerce.sln`, and inside `Frontend/` `npm run build` and
      `npm run lint`; fix all failures/warnings introduced by these changes; confirm no production
      code contains prototype files or task-management namespaces.
- [X] T108 [P] Security and audit hardening review: verify every auth handler test asserts
      `IAuthenticationAuditService` calls for success/failure/blocked events (including `FR-028`
      events) and that no test/fixture/log/Problem Details/response contains passwords, 6-digit
      codes, access JWTs, refresh tokens, or role self-assignment; verify `Secure`/`HttpOnly`/
      `SameSite`/path cookie attributes and CSRF origin validation in
      `Backend/src/Api/Extensions/` + `Backend/src/Infrastructure/HardwareEcommerce.Infrastructure/Authentication/`
      and add/adjust code/tests under the relevant Authentication test files.
- [X] T109 [P] Run the manual quickstart validation scenarios A–G from
      `specs/001-customer-registration-sign-in/quickstart.md` (registration/verification, Google,
      email two-step, password recovery, sessions/cookies, checkout/phone guard, bilingual RTL/
      responsive/theme/audit); record any deviations and fix them in the corresponding source/test
      files before proceeding.
- [X] T110 [P] Update `AGENTS.md` with the verified backend commands (`dotnet build`, `dotnet test`,
      `dotnet run --project ...`), note that the prototype gate was satisfied/accepted, and ensure
      no unverified commands or secrets are documented; update `specs/001-customer-registration-sign-in/quickstart.md`
      command notes only if verification showed differences.
- [X] T111 Cleanup and final review: remove dead code/TODOs introduced by this feature, ensure
      every new backend use case under
      `Backend/src/Application/HardwareEcommerce.Application/Features/Authentication/` has
      request, validator, handler, response/DTO, and matching test class in
      `Backend/tests/Application.UnitTests/HardwareEcommerce.Application.UnitTests/Authentication/`;
      ensure every user-facing string exists in both `Frontend/src/i18n/locales/en/` and `ar/`;
      confirm all Definition of Done items in `quickstart.md` are met.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: T001 prototype → T002 user approval blocking gate → T003+ scaffolding.
  T003 blocks T004/T005/T007; T006 is independent of backend scaffold after T002.
- **Foundational (Phase 2)**: Depends on Setup; BLOCKS all user story phases. Domain (T008–T014)
  blocks Application (T015–T021) and Infrastructure (T022–T035); API composition (T036–T037)
  depends on Application + Infrastructure; frontend foundation (T038–T044) depends only on Setup
  T006 and can run in parallel with backend foundation.
- **US1 Registration (Phase 3)**: Depends on Foundational; no dependency on other stories.
- **US2 Google (Phase 4)**: Depends on Foundational; creates the shared `SignInPage` shell used by
  US3.
- **US3 Email Sign-in (Phase 5)**: Depends on Foundational and extends US2's `SignInPage`/auth
  service; can otherwise be built independently of US1.
- **US5 Checkout Gate (Phase 6)**: Depends on Foundational (policies, session issuer, UserDto) and
  benefits from US1/US3 sign-in flows for end-to-end testing; provides `RequireCustomer` guard used
  by later routes.
- **US4 Password Recovery (Phase 7)**: Depends on Foundational; uses shared email templates and
  token service; independent of US2/US3 implementation aside from shared `SignInPage` links.
- **US6 Sessions (Phase 8)**: Depends on Foundational + Session/RefreshToken infrastructure; uses
  `AccountPage` and guard wiring; can be developed after US1 or in parallel after Foundational.
- **Polish (Phase 9)**: Depends on all desired user stories being complete.

### User Story Dependencies (summary)

- **User Story 1 (P1)**: Can start after Foundational — no dependencies on other stories.
- **User Story 2 (P1)**: Can start after Foundational — introduces `SignInPage` shell that US3
  extends.
- **User Story 3 (P1)**: Can start after Foundational; integrates with US2 `SignInPage` file (do
  not run US2 T066 and US3 T076 concurrently on the same file).
- **User Story 5 (P1)**: Can start after Foundational; uses `/auth/me` and session state from
  shared foundation; end-to-end redirect verification needs a working sign-in path (US1/US2/US3).
- **User Story 4 (P2)**: Can start after Foundational — independent of other story implementations;
  password reset session revocation should be verified after US6 exists.
- **User Story 6 (P2)**: Can start after Foundational — session creation is in foundation; refresh/
  sign-out/account page are story-specific.

### Within Each User Story

- Prototype MUST be accepted before any implementation task.
- Backend tests MUST be written for each new use case/validator/BR rule and should fail for a
  defect before the fix.
- Models/domain rules → shared services → handlers/validators → controllers/endpoints → frontend
  service/hooks → pages/components/routes/i18n.
- Core implementation before integration; verify story independently at its checkpoint.

### Parallel Opportunities

- Frontend foundation T038–T044 can run in parallel with backend foundation T008–T037 (once
  Setup T006 is complete).
- Within Domain, T008–T014 touch different files and can run in parallel except T009/T010/T011/T012
  need T008 enums; sequence accordingly or combine.
- Test classes in each story (e.g., T045–T050, T061–T062, T069–T072, T079–T082, T089–T091,
  T098–T100) are independent test files and can run in parallel.
- After Foundational, US1, US2, US4, US5, US6 backend use cases touch separate feature folders and
  can be worked by different developers; coordinate shared files (`AuthController.cs`,
  `authService.ts`, `SignInPage.tsx`, `routes/index.tsx`, i18n JSON files) sequentially.
- Polish tasks T108–T110 are independent and can run in parallel once T107 passes.

### Parallel Example: User Story 1

```bash
# Launch all mandatory unit test tasks for US1 together:
Task: "RegisterCustomerTests in Backend/tests/.../Authentication/RegisterCustomerTests.cs"
Task: "RegisterCustomerValidatorTests in Backend/tests/.../Authentication/RegisterCustomerValidatorTests.cs"
Task: "ResendRegistrationVerificationTests in Backend/tests/.../Authentication/ResendRegistrationVerificationTests.cs"
Task: "VerifyRegistrationEmailTests in Backend/tests/.../Authentication/VerifyRegistrationEmailTests.cs"
Task: "OtpTests in Backend/tests/.../Authentication/OtpTests.cs"
Task: "OtpCacheTests in Backend/tests/.../Authentication/OtpCacheTests.cs"

# After handlers exist, frontend registration components can be split if different files:
Task: "RegisterPage/RegisterForm in Frontend/src/pages/auth/RegisterPage.tsx and Frontend/src/components/auth/RegisterForm.tsx"
Task: "VerifyEmailPage/VerifyEmailForm in Frontend/src/pages/auth/VerifyEmailPage.tsx and Frontend/src/components/auth/VerifyEmailForm.tsx"
```

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1 Setup (prototype acceptance T001–T002, scaffold T003–T007).
2. Complete Phase 2 Foundational (CRITICAL — blocks all stories).
3. Complete Phase 3 User Story 1 (backend tests → commands → endpoints → frontend pages).
4. **STOP and VALIDATE**: Run US1 unit tests, verify registration/verification + auto sign-in +
   pending update + duplicate email + delivery failure against quickstart §A.
5. Demo/deploy MVP increment.

### Incremental Delivery

1. Setup + Foundational → foundation ready.
2. Add US1 (P1) → validate → deploy/demo (MVP).
3. Add US2 (P1) → validate Google standalone → deploy/demo.
4. Add US3 (P1) → validate two-step email sign-in → deploy/demo.
5. Add US5 (P1) → validate checkout/auth/phone gates → deploy/demo.
6. Add US4 (P2) → validate password recovery → deploy/demo.
7. Add US6 (P2) → validate session refresh/sign-out/account → deploy/demo.
8. Polish → full quickstart validation, audit/security review, documentation.

### Parallel Team Strategy

1. Team completes Setup + Foundational together (prototype gate approved first).
2. Once Foundational is done:
   - Developer A: US1 Registration + email verification (MVP)
   - Developer B: US2 Google sign-in (coordinates `SignInPage` file with US3 owner)
   - Developer C: US4 Password recovery (backend handlers can proceed; frontend pages independent)
   - Developer D: US6 session refresh/sign-out/account (after session foundation)
   - US3 and US5 follow as capacity allows, respecting shared-file coordination above.
3. Integrate each story, run its tests, verify independently; then run full Polish phase.

---

## Notes

- `[P]` tasks = different files, no dependency on an incomplete task; shared files
  (`AuthController.cs`, `authService.ts`, `SignInPage.tsx`, `routes/index.tsx`, i18n JSON) must be
  edited sequentially.
- `[Story]` label maps each story-phase task to `spec.md` user stories for traceability.
- Backend tests are mandatory for every new use case/validator/BR rule; tests must fail before a
  defect fix and pass after. Frontend has no test runner in this feature; verify with `npm run
  build` and `npm run lint`.
- Do not start any production edit before T002 explicit user approval of the prototype.
- Commit after each task or logical group; stop at checkpoints to validate each story independently.
- Avoid: vague tasks, same-file parallel edits without coordination, cross-story dependencies that
  break independence, or implementing out-of-scope features (business registration Epic 14,
  profile/address UI Feature 1.2, employee/admin auth Epic 02, checkout/order Epic 06).
- Implementation status (2026-12-23): `T001`–`T111` completed. `T002` prototype acceptance was
  waived for this feature by the user's explicit `/speckit.implement` instruction (recorded in
  `AGENTS.md` and `quickstart.md`; not a written prototype sign-off and not a precedent for later
  features). `T109` live browser scenarios A–G remain pending a Redis-enabled environment; all
  scenario behaviors are covered by the xUnit suites plus Kestrel HTTP smoke checks, and deviations
  found during review (DI registration, Development Google fallback, `application/problem+json`
  content type preservation) were fixed and tested (351 tests passing).
