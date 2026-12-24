# Implementation Plan: Customer Registration & Sign-In

**Branch**: `001-customer-registration-sign-in` | **Date**: 2026-12-23 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-customer-registration-sign-in/spec.md`

## Summary

Deliver Epic 01 / Feature 1.1 (`US-01.1.1`, `US-01.1.2`, `BR-01`, `NFR-02/03/05/06`): individual customer
registration with 6-digit email verification, "Continue with Google" registration/sign-in
(`Microsoft.AspNetCore.Authentication.Google`),
two-step email sign-in (password first, then emailed 6-digit code), emailed password recovery,
cookie-based JWT access + rotating refresh sessions, a server-enforced authentication gate for
checkout, and the order-creation phone-number guard. The customer-facing UI is bilingual
(English/Arabic, LTR/RTL), responsive, and light/dark themed per `Frontend/DESIGN.md`.

The repository has no `Backend/` yet, so this feature also scaffolds the .NET 10 Clean
Architecture solution and the xUnit test project. Per Constitution Principle II, **no production
frontend or backend code is written until the standalone prototype
`Frontend/Prototypes/customer-registration-sign-in.html` is accepted by the user.**

## Technical Context

**Language/Version**: Backend C# on .NET 10 (`net10.0`; environment has SDK 11.0.101 and the .NET 10
runtime, so the solution targets `net10.0`). Frontend TypeScript ~7.0.2, React 19, Vite 8.

**Primary Dependencies**:
- Backend (from the constitution baseline, added when scaffolding): ASP.NET Core, EF Core 10,
  ASP.NET Core Identity (`UserManager<User>`, `IdentityDbContext`, `User : IdentityUser<Guid>`
  with a `Role` field: `Employee = 1`, `Customer = 2`, `Admin = 3`),
  `Microsoft.AspNetCore.Authentication.Google` (external Google login
  handler), MediatR, FluentValidation, ErrorOr, Mapster, Serilog, API versioning,
  StackExchange.Redis, MailKit (SMTP). User-confirmed 2026-12-23: Microsoft Identity handles
  accounts/passwords through `UserManager`, and Google sign-in uses
  `Microsoft.AspNetCore.Authentication.Google` rather than a custom OIDC client.
- Frontend (already present): React 19, Vite 8, TypeScript 7, Tailwind CSS v4, shadcn/ui (radix-nova,
  RTL enabled), Redux Toolkit + React Redux, react-icons.
- Frontend additions required by the constitution's reference patterns: React Router v7 (config
  routes/guards), TanStack Query, Axios, Formik + Yup, i18next + react-i18next, Framer Motion, Sonner.

**Storage**: SQL Server for Identity tables (`AspNetUsers` as `User`, `AspNetUserLogins`
for Google external logins), OTP rows (`Otp` with `OtpType`: `VerifyEmail`, `EmailSignIn`,
`ResetPassword`), sessions, refresh tokens, and authentication audit events. Redis (via
`StackExchange.Redis`) for distributed rate-limit counters and OTP cache (`ICacheService` /
`RedisCacheService`, key `cache:otp:{type}:{sha256(email)}`, hashed-code metadata only, TTL =
OTP expiry; SQL remains source of truth). The Google authentication handler manages its own OAuth
state/correlation. No secrets in committed settings; configuration via environment
variables / user-secrets. Local development uses a configurable SMTP dev sender and Google OAuth
test credentials supplied by the operator.

**Testing**: xUnit + Moq backend unit tests under `Application.UnitTests.<Feature>` (every new use
case/handler, validator, token/session rule, and applicable `BR-xx` rule). Frontend has no test
runner; verification uses the existing `npm run build` and `npm run lint`. Backend build/test/run
commands MUST be verified once the solution is scaffolded and then recorded in `AGENTS.md`; do not
treat the intended commands in `quickstart.md` as documented until verified.

**Target Platform**: Web application — customer storefront responsive across desktop, tablet, and
mobile; English (`ltr`) and Arabic (`rtl`); light "paper" and dark "after-hours" themes.

**Project Type**: Monorepo web application — `Frontend/` (existing React app) and `Backend/`
(new ASP.NET Core Clean Architecture solution + xUnit test project).

**Performance Goals**: No BRD/PRD numeric performance or availability targets exist (§14 keeps them
open). Do not invent numeric NFRs. Feature success criteria (e.g., 95% of registration tokens
completed within 2 minutes, 95% of auth emails delivered within 2 minutes, 15-minute access
credential, 30-day rolling refresh window) are validation targets from the spec, not infrastructure
guarantees.

**Constraints**:
- Egypt-only operation; secrets, passwords, and token values MUST never appear in responses, logs,
  or audit records.
- Authentication and the checkout/phone gates MUST be enforced server-side; frontend guards are UX
  only (`NFR-06`, `BR-01`).
- Access credential 15 minutes; refresh credential 30 days rolling, rotated on every renewal, reuse
  of a rotated refresh credential rejects/revokes the session chain; tokens transported only over
  secure connections in `HttpOnly`, `Secure` cookies not readable by page scripts (`FR-021`,
  `FR-026`).
- Defaults carried from the spec: 6-digit numeric codes, 10-minute expiry, 5 failed attempts per
  token, 3 token requests / 15 minutes per email, 5 failed Step 1 attempts / 15 minutes per email
  and per IP, password minimum 8 characters, phone format validated (Egyptian mobile format
  assumption, configurable).
- No token value or password in logs; all events recorded in the authentication audit trail.
- Prototype gate: standalone HTML at `Frontend/Prototypes/customer-registration-sign-in.html`
  (assets under `Frontend/Prototypes/assets/`) accepted before any app code changes.
- Scope boundary: individual customer accounts only; business registration/approval (Epic 14),
  profile/address management UI (Feature 1.2), and employee/admin auth (Epic 02) are out of scope.
  This feature provides the authentication gate, session contract, and order-creation phone guard
  that later features consume.

**Scale/Scope**: Initial backend scaffold (4 source projects + unit test project) and Epic 01
Feature 1.1. Application use cases: `RegisterCustomer`, `ResendRegistrationVerification`,
`VerifyRegistrationEmail`, `SignInEmailStep1`, `VerifyEmailSignInToken`, `RequestPasswordReset`,
`ResetPassword`, `SignInWithGoogle`, `RefreshToken`, `SignOut` (commands) and `GetCurrentUser`
(shared current-user query for the whole system), `GetCheckoutEligibility` (queries). Frontend:
authentication routes/pages, guards, session bootstrap/refresh, i18n namespaces, theme tokens, and
one accepted prototype covering all states.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] **I. Requirements Fidelity**: Feature cites `US-01.1.1`, `US-01.1.2`, `BR-01`, `NFR-02`,
  `NFR-03`, `NFR-05`, `NFR-06`, and BRD §7.1.1/§10.2. No BRD/PRD conflict identified. PRD §14's
  "exact registration fields and identity-verification process" are confirmed by the user in the
  spec; every other §14 item (including numeric NFRs, phone validation rules beyond "format
  validated", notification preferences) stays unapproved and is either marked as an assumption or
  left to its owning epic.
- [x] **II. Prototype Gate (NON-NEGOTIABLE)**: Plan includes the standalone prototype
  `Frontend/Prototypes/customer-registration-sign-in.html` (+ assets) as the first blocking task
  with all required flows/states: mobile/tablet/desktop, `en`/`ar` RTL, loading, empty/signed-out,
  error, and permission-restricted states. Implementation tasks are blocked until explicit user
  acceptance. The prototype contract is in `contracts/ui-flows.md`.
- [x] **III. Domain Integrity**: Authentication and its gates are server-enforced; permission model
  is not expanded beyond customer-only access (`NFR-06`); duplicate registration and concurrent
  submissions are race-safe via unique normalized email + transactional token supersession; audit
  events are written for every security-relevant auth action; no passwords/tokens are logged.
- [x] **IV. Backend Architecture**: `Api -> Application -> Domain <- Infrastructure` dependency
  direction, CQRS layout under `Application/Features/Authentication/{commands,queries}/`, `ErrorOr<T>`
  handlers, thin controllers mapping with `ProblemDetails`, `IUnitOfWork` repositories, FluentValidation
  pipeline, server-side policies, EF configurations in Infrastructure. Uses .NET 10, SQL Server,
  EF Core, ASP.NET Core Identity with `UserManager` and `Microsoft.AspNetCore.Authentication.Google`,
  Redis, MediatR, FluentValidation, Mapster, Serilog, API versioning, and cookie JWT access/refresh
  tokens. **User-directed deviation:** per the user's explicit instruction (2026-12-23), accounts and
  passwords are handled through ASP.NET Core Identity `UserManager`; this requires the Domain
  `User` entity to derive from `IdentityUser<Guid>` (Identity package reference in
  Domain) and Application handlers to inject `UserManager<User>` (Identity Core package
  reference in Application). Both are recorded and justified in Complexity Tracking.
  `User` carries the role field `Role` (`UserRole`: `Employee = 1`, `Customer = 2`,
  `Admin = 3`); this feature always creates `Customer` users and never accepts a client-supplied
  role. Authorization policies check `Role` server-side; employee/admin features consume the same
  `User` entity and shared `GetCurrentUser` query later.
- [x] **V. Frontend Architecture**: `routes -> pages -> feature components`, shadcn/ui primitives,
  TanStack Query for server state, Redux Toolkit for auth/session/UI state, Axios with
  `withCredentials: true` and single-flight 401 refresh queue, centralized endpoint builders in
  `src/config.ts`, i18next `en`/`ar` with `dir`/`lang` switching, tokens/fonts/patterns from
  `Frontend/DESIGN.md` and `Frontend/Prototypes/assets/` styling.
- [x] **VI. Testing Discipline**: Every new backend use case/domain rule gets `[Fact]`/`[Theory]`
  xUnit tests with Moq in `Application.UnitTests.Authentication` following the
  `MethodName_Should_ExpectedBehavior_WhenCondition` naming and Arrange/Act/Assert blocks. Test
  commands verified in `AGENTS.md` before documented.

**Post-Design Re-check (after Phase 1)**: PASS with one user-approved deviation recorded in
Complexity Tracking (`User : IdentityUser<Guid>` in Domain so `UserManager<User>` can manage
users for all roles, and `Microsoft.AspNetCore.Authentication.Google` for Google login).

## Project Structure

### Documentation (this feature)

```text
specs/001-customer-registration-sign-in/
├── spec.md              # Feature specification (input)
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/           # Phase 1 output
│   ├── auth-api.md      # REST endpoints, Problem Details, cookies, error codes
│   ├── email-tokens.md  # OTP contract (OtpType enum, cache, code lifecycle, templates, delivery)
│   └── ui-flows.md      # Prototype and frontend route/state contract
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)

```text
Backend/
├── HardwareEcommerce.sln
├── src/
│   ├── Api/
│   │   └── HardwareEcommerce.Api/
│   │       ├── Controllers/v1/AuthController.cs
│   │       ├── Polices/                     # Permission/auth policies + requirement handlers
│   │       │   ├── CustomerOnlyRequirement.cs
│   │       │   ├── CustomerOnlyHandler.cs
│   │       │   └── CheckoutEligibilityRequirement.cs
│   │       ├── Extensions/                  # Cookie auth, rate limiter, ProblemDetails, DI
│   │       ├── Program.cs
│   │       └── appsettings*.json
│   ├── Application/
│   │   └── HardwareEcommerce.Application/
│   │       ├── Abstractions/                # IJwtTokenService, IEmailSender, ICodeHasher,
│   │       │                                # IRateLimiter, ICacheService (Redis OTP cache), IClock,
│   │       │                                # IAuthenticationAuditService, ICheckoutEligibilityGuard
│   │       ├── Features/Authentication/
│   │       │   ├── commands/
│   │       │   │   ├── RegisterCustomer/
│   │       │   │   ├── ResendRegistrationVerification/
│   │       │   │   ├── VerifyRegistrationEmail/
│   │       │   │   ├── SignInEmailStep1/
│   │       │   │   ├── VerifyEmailSignInToken/
│   │       │   │   ├── RequestPasswordReset/
│   │       │   │   ├── ResetPassword/
│   │       │   │   ├── SignInWithGoogle/     # resolves/links/activates/creates via UserManager
│   │       │   │   ├── RefreshToken/
│   │       │   │   └── SignOut/
│   │       │   └── queries/
│   │       │       ├── GetCurrentUser/       # shared current-user query for the whole system
│   │       │       └── GetCheckoutEligibility/
│   │       ├── Common/Behaviors/            # ValidationBehavior, LoggingBehavior, etc.
│   │       └── DependencyInjection.cs
│   ├── Domain/
│   │   └── HardwareEcommerce.Domain/
│   │       ├── Entities/                    # User : IdentityUser<Guid> (Role field),
│   │       │                                # Otp, UserSession,
│   │       │                                # SessionRefreshToken, AuthenticationEvent
│   │       ├── Enums/                       # UserRole (Employee=1, Customer=2, Admin=3),
│   │       │                                # OtpType, OtpStatus,
│   │       │                                # AuthenticationEventType, AuthenticationOutcome
│   │       ├── ValueObjects/                # NormalizedEmail, EgyptianPhoneNumber (validation)
│   │       └── Rules/                       # Token policy + checkout phone guard invariants
│   └── Infrastructure/
│       └── HardwareEcommerce.Infrastructure/
│           ├── Persistence/                 # AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>,
│           │   │                            # EF configurations, migrations
│           │   ├── Configurations/
│           │   ├── Repositories/
│           │   └── UnitOfWork.cs
│           ├── Identity/                    # AddIdentityCore<User>, UserManager setup,
│           │                                # IdentityErrorDescriber, password options
│           ├── Authentication/              # JwtTokenService, cookie auth events, CodeHasher,
│           │                                # Google external scheme + callback handling
│           ├── Email/                       # SmtpEmailSender, template renderer (en/ar)
│           ├── Caching/                     # RedisCacheService (OTP cache) + RedisRateLimiter
│           ├── Auditing/                    # AuthenticationAuditService
│           └── DependencyInjection.cs
└── tests/
    └── Application.UnitTests/
        └── HardwareEcommerce.Application.UnitTests/
            └── Authentication/              # <UseCase>Tests classes, test builders/fakes

Frontend/
├── Prototypes/
│   ├── customer-registration-sign-in.html   # BLOCKING prototype (new)
│   ├── assets/customer-registration-sign-in.css
│   ├── assets/customer-registration-sign-in.js
│   ├── assets/fonts/                        # existing Inter + Readex Pro assets
│   └── storefront-homepage.html             # existing, untouched
└── src/
    ├── config.ts                            # centralized endpoint builders (new)
    ├── lib/
    │   ├── apiClient.ts                     # Axios withCredentials + single-flight 401 refresh
    │   ├── queryClient.ts                   # TanStack Query client
    │   └── utils.ts
    ├── i18n/
    │   ├── index.ts
    │   └── locales/{en,ar}/{common,auth}.json
    ├── types/auth.ts                        # API DTOs separate from UI types
    ├── services/authService.ts
    ├── store/
    │   ├── index.ts
    │   ├── hooks.ts
    │   └── slices/authSlice.ts              # session user + UI language/theme
    ├── hooks/useAuth.ts, useRequireAuth.ts, useCheckoutGate.ts
    ├── components/ui/                       # shadcn primitives
    ├── components/auth/                     # small single-responsibility auth components
    ├── pages/auth/                          # RegisterPage, VerifyEmailPage, SignInPage,
    │                                        # VerifySignInPage, ForgotPasswordPage,
    │                                        # ResetPasswordPage, AccountPage
    ├── routes/
    │   ├── index.tsx                        # router config
    │   └── guards.tsx                       # RequireCustomer, GuestOnly, ReturnUrl handling
    ├── App.tsx
    ├── index.css                            # theme tokens from DESIGN.md
    └── main.tsx
```

**Structure Decision**: Two top-level projects fixed by `AGENTS.md`: `Frontend/` (existing Vite
app) and `Backend/` (new Clean Architecture solution matching the `HamdyCS/TaskManagments`
reference structure). Backend namespaces use the `HardwareEcommerce` prefix and never copy
task-management namespaces, roles, or entities. Frontend follows the reference
`routes -> pages -> feature components` layout with feature hooks/services and per-feature i18n
namespaces.

## Complexity Tracking

> One constitution deviation, explicitly directed by the user on 2026-12-23.

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| `Domain` references Identity packages so `User : IdentityUser<Guid>` (Constitution IV says Domain has zero external dependencies) | User explicitly required Microsoft Identity to handle accounts/password hashing through `UserManager`. EF Core's Identity stores and `UserManager<User>` require an `IdentityUser`-derived entity. A single Identity user with `Role` (1 Employee, 2 Customer, 3 Admin) serves customer and future employee/admin features. | Pure-Domain `User` + `IPasswordHasher<User>` (previous plan): rejected by the user's explicit direction to use `UserManager`. Putting `ApplicationUser : IdentityUser` in Infrastructure instead would either duplicate the user entity or force Application handlers to depend on Infrastructure, which violates dependency direction more severely. |
| Application handlers inject `UserManager<User>` (instead of a repository-only identity abstraction) | User explicitly required Identity/`UserManager` handling. | A custom `IIdentityService` wrapper over `UserManager`: not prohibited, but the user asked for `UserManager` directly; handlers remain testable via mocked `UserManager` dependencies (`UserManager` has virtual methods and can be mocked with Moq/backing `IUserStore`). If mocking `UserManager` proves brittle, a thin wrapper can be introduced without changing the public contract. |
