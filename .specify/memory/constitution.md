<!--
Sync Impact Report
Version change: template (unversioned) → 1.0.0
Modified principles (initial ratification — template placeholders replaced):
- Template principle 1 → I. Requirements Fidelity & Open Decisions
- Template principle 2 → II. Prototype Gate Before Implementation (NON-NEGOTIABLE)
- Template principle 3 → III. Domain Integrity & Server-Enforced Permissions
- Template principle 4 → IV. Backend Architecture & Conventions
- Template principle 5 → V. Frontend Architecture & Conventions
- Added → VI. Testing Discipline (xUnit)
Added sections: Core Principles (I–VI); Technical & Operational Constraints;
Development Workflow & Quality Gates; Governance
Removed sections: None
Templates requiring updates:
- ✅ .specify/templates/plan-template.md — Constitution Check gates populated and
  source-layout guidance aligned with Frontend/ and Backend/
- ✅ .specify/templates/spec-template.md — Added BRD/PRD traceability and prototype-gate notes
- ✅ .specify/templates/tasks-template.md — Backend tests marked mandatory, prototype gate
  task added, path conventions and test examples aligned
- ✅ .opencode/commands/speckit.tasks.md — Replaced "tests are OPTIONAL" default with
  constitution-mandated backend test tasks
Follow-up TODOs: None
-->

# Hardware E-commerce Platform Constitution

## Core Principles

### I. Requirements Fidelity & Open Decisions

`Docs/BRD.md` (BRD v3.0) is the requirements source of truth; `Docs/PRD.md` (PRD v1.0) is a
draft derived from it. Where they conflict, the BRD MUST prevail and the PRD mismatch MUST be
flagged. Both documents are pending client approval, and PRD §14 lists open product decisions
(thresholds, permission catalogue, formulas, promotion stacking, and others); these MUST NOT
be promoted to approved requirements without explicit user confirmation. Specs, plans, tasks,
and tests MUST cite the applicable PRD user-story IDs (`US-xx.x.x`) and business rules
(`BR-01`–`BR-22`). A feature is done only when its acceptance criteria and applicable `BR-xx`
rules are satisfied.

### II. Prototype Gate Before Implementation (NON-NEGOTIABLE)

Every feature MUST have an accepted standalone HTML prototype before any production frontend
or backend code is written. Prototypes MUST live at `Frontend/Prototypes/<feature-slug>.html`
(with assets under `Frontend/Prototypes/assets/`), never inside `Frontend/src/` or app code,
and MUST open directly in a browser without a build step. Each prototype MUST show the real
flow and the relevant states: mobile, tablet, and desktop layouts; `en` and `ar` RTL for
customer-facing screens; and loading, empty, error, and permission-restricted states. Design
MUST follow `Frontend/PRODUCT.md`, `Frontend/DESIGN.md`, and the Impeccable skill rather than
a generic or templated visual style. After delivering a prototype, work MUST stop and wait
for explicit user approval or requested changes before editing app code. If a feature appears
to have no UI, confirm the prototype requirement with the user before coding.

### III. Domain Integrity & Server-Enforced Permissions

The following non-negotiable rules MUST hold in every feature:

- **Accounts and access:** Guests may browse and use the cart, but checkout requires an
  authenticated customer. B2B features and installments require an approved business account.
  Only Admin creates employee accounts and assigns or modifies permissions. Employee access is
  determined by individually assigned permissions; templates are shortcuts only and never
  override actual assignments. Employees cannot grant themselves permissions; customers cannot
  access admin functions. Authorization MUST be enforced server-side; frontend guards are UX
  only.
- **Payments:** Reject payment requests originating outside Egypt. Paymob success
  auto-confirms payment and order. COD has no online transaction, deducts inventory
  immediately, and requires employee contact and confirmation before fulfillment. Payment
  retries and duplicate Paymob notifications MUST be idempotent: no duplicate orders,
  deductions, or financial operations. Installments are 3 monthly payments of one-third each
  and are available only to approved business customers; individual customers never get them.
- **Inventory:** Per-warehouse stock MUST distinguish Total, Available, and Reserved. Validate
  availability at confirmation and prevent overselling under concurrency. Online fulfillment
  picks Cairo warehouses first, then the nearest warehouse to Cairo with stock. Transfers keep
  total stock unchanged; damaged stock is recorded separately.
- **Orders and returns:** Order numbers are unique; statuses are Pending, Confirmed,
  Processing, Ready for Shipping, Shipped, Out for Delivery, Delivered, Cancelled, Returned,
  with status history retained. Customers may cancel only until Out for Delivery. Cancellation
  restores deducted stock exactly once. COD cancellations and returns need no online refund;
  eligible card-paid orders do. Returns cover manufacturing defects only, reported within 15
  days, reviewed by Customer Support, and are never auto-approved. Manufacturer/distributor
  warranty claims are out of scope.
- **Shipping and traceability:** Shipping cost comes from the delivery governorate; Bosta
  integration is a mock/simulation, not a live provider. Important operations MUST be recorded
  in audit history with the responsible employee identifiable.

### IV. Backend Architecture & Conventions

The backend MUST follow the Clean Architecture and CQRS patterns of the reference repository
(HamdyCS/TaskManagments), adapted to this domain rather than copied with task-management
namespaces, roles, or entities:

- Dependency direction MUST be `Api -> Application -> Domain <- Infrastructure`; `Domain` has
  zero external dependencies.
- Use cases MUST live under `Application/Features/<Area>/commands/<UseCase>/` and
  `.../queries/<UseCase>/`, each with a request record, handler, FluentValidation validator,
  and DTO as applicable. Reads belong under `queries/` even if a reference example is misplaced.
- Handlers MUST return `ErrorOr<T>` for expected failures. Controllers stay thin: read the
  request and auth context, call `IMediator.Send`, and map with `Match(...)`; failures become
  RFC 7807 Problem Details via `ToProblemDetailsObjectResult()`.
- FluentValidation MUST run through the MediatR `ValidationBehavior` pipeline; do not
  duplicate validation manually in controllers.
- Persistence MUST go through `IUnitOfWork` (repositories exposed as properties), never
  repositories injected directly into handlers. Use UoW transactions for multi-step
  stock/order/payment writes. EF configurations and migrations live in Infrastructure.
- Permissions MUST be enforced with server-side policies/requirement handlers (the reference
  `Api/Polices` pattern, adapted to permission claims), never job-title roles.
- Reference baseline to reuse when consistent with scaffolding decisions: .NET 10, SQL Server,
  EF Core, ASP.NET Core Identity, Redis, MediatR, FluentValidation, Mapster, Serilog, API
  versioning, rate limiting, and JWT access/refresh tokens in HttpOnly cookies. Secrets MUST
  stay out of committed settings.

### V. Frontend Architecture & Conventions

The frontend MUST follow the structure and patterns of the reference repository
(HamdyCS/task-managments-frontend), adapted to this domain:

- Flow MUST be `routes -> pages -> feature components`. Shared primitives live in
  `components/ui` and MUST use shadcn/ui rather than hand-rolled primitives; feature components
  live under `components/<feature>/`. Keep API DTOs separate from UI types.
- State MUST be split: TanStack Query for server state (query keys, mutations, invalidation);
  Redux Toolkit for client/session/UI state (auth user, theme, language, UI selections).
- The API layer MUST use Axios instances with `withCredentials: true` and a single-flight 401
  refresh queue; endpoint builders MUST be centralized in `src/config.ts`.
- Reuse the reference patterns instead of adding competing libraries: React Router v7 config
  routes/guards, Formik + Yup, i18next + react-i18next, Framer Motion, Sonner, and Chart.js.
- Styling MUST use Tailwind CSS variables/theme tokens and shadcn/ui, avoiding hardcoded
  palette values; icons MUST come from `react-icons`. The visual system is defined by
  `Frontend/DESIGN.md`.
- Every user-facing string MUST go through i18next with both `en` and `ar` translations.
  Switching language MUST update `dir` (`rtl`/`ltr`) and `lang`. Customer-facing screens MUST
  work on desktop, tablet, and mobile. Copy uses the Egyptian Arabic register defined in
  `Frontend/PRODUCT.md`.
- Naming MUST match the reference: `PascalCase.tsx` components/pages (`XxxPage.tsx`),
  `useSomething` hooks, per-feature route configs, and per-feature translation namespaces.
  Keep components small and single-responsibility.

### VI. Testing Discipline (xUnit)

Backend use cases and domain rules MUST be covered by xUnit unit tests in the project's
established style:

- Test projects use xUnit and Moq. Unit tests live under the namespace
  `Application.UnitTests.<Feature>` (for example `Application.UnitTests.Users`) with a class
  named `<UseCase>Tests` (for example `CreateUserTests`).
- Each test class constructs its mocks and system under test in the constructor, configuring
  Moq with `Setup` and `It.IsAny<T>()` as needed (for example
  `_userRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<User>()))...`).
- Every test body MUST use `// Arrange`, `// Act`, and `// Assert` sections.
- A single scenario uses `[Fact]`; input variations use `[Theory]` with `[InlineData(...)]`.
  Test method names MUST follow `MethodName_Should_ExpectedBehavior_WhenCondition` (for example
  `CreateUserAsync_Should_ReturnNewUser_WhenCreateUserDtoIsValid`).
- Assertions MUST use xUnit asserts (for example `Assert.IsType<T>`,
  `Assert.ThrowsAsync<T>`, `Assert.Equal`). Invalid-input paths MUST be covered with
  `[Theory]`/`[InlineData]` where practical.
- Backend tests MUST cover the `BR-xx` rules relevant to the change (idempotency, concurrency,
  permissions, inventory/refund integrity). A new backend use case MUST include its unit tests
  in the same change; a defect fix MUST include a regression test that fails without the fix.
- Test and build commands MUST be verified before being documented in `AGENTS.md`; do not
  invent commands. Frontend verification uses the verified commands recorded there.

## Technical & Operational Constraints

- **Repository state:** `Frontend/` is scaffolded with dependencies installed and has no
  feature screens yet. `Backend/` and backend test projects are not scaffolded; no CI configs
  exist. Verified frontend commands (run inside `Frontend/`): `npm run dev`, `npm run build`
  (`tsc -b && vite build`), `npm run lint` (oxlint), `npm run preview`. Add verified backend
  and test commands to `AGENTS.md` when scaffolding defines them; never invent them.
- **Product scope:** Egypt-only computer hardware/accessories commerce and operations platform
  (storefront, admin/employee workspace, B2B) with EGP pricing, Arabic + English/RTL, Paymob
  card payments, simulated Bosta shipping, multiple warehouses, branch sales, reports, and
  audit history, designed with future geographic expansion in mind.
- **Frontend stack (verified in `Frontend/package.json`):** React 19, Vite 8, TypeScript 7,
  Tailwind CSS v4 via `@tailwindcss/vite` (CSS-first in `src/index.css`, no
  `tailwind.config.js`), shadcn/ui (`radix-nova`, RTL enabled in `components.json`), Redux
  Toolkit + React Redux (`src/store`), react-icons. TypeScript 7 rejects `baseUrl`; the `@/`
  alias is configured via `paths` only in `tsconfig.app.json` and `vite.config.ts`.
- **EF migrations:** Migration names MUST follow `<verb>_<entity/table_name>_<details_or_purpose>`
  (per the `ef-migration-naming` skill).
- **External integrations:** Paymob (card payments, status tracking, retries, eligible
  refunds); Mock Shipping Provider simulating Bosta (shipment creation, reference, status
  updates, tracking); transactional email and in-app notifications; PDF invoices and PDF
  reports; Excel report exports. Manufacturer/distributor warranty claims are out of scope.
- **Requirements and design references:** `Docs/BRD.md`, `Docs/PRD.md`,
  `Frontend/PRODUCT.md`, `Frontend/DESIGN.md`, and `AGENTS.md` (runtime conventions).

## Development Workflow & Quality Gates

- Features follow the installed Spec Kit flow (`/speckit.specify` → `/speckit.clarify` →
  `/speckit.plan` → `/speckit.tasks` → `/speckit.implement` in `.opencode/commands/`). Ask the
  user to resolve PRD §14 open decisions; never silently guess.
- **Prototype gate:** For any feature with UI (customer, admin, or employee), the standalone
  prototype MUST be created, reviewed, and explicitly accepted by the user before any task
  edits production app code. Tasks MUST include prototype creation as a blocking task and
  stop point.
- **Plan gate:** Every implementation plan MUST include a Constitution Check covering
  Principles I–VI before Phase 0 research and re-check after Phase 1 design. Violations MUST
  be recorded in Complexity Tracking with the need and rejected simpler alternative; the
  Prototype Gate cannot be waived.
- **Implementation checks:** Preserve architecture boundaries; new backend use cases include
  request, validator, handler, DTO, and xUnit tests; new user-facing strings update both `en`
  and `ar` translation namespaces; server-side permission enforcement and audit history are
  included for every authorized/important operation.
- **Verification before completion:** Backend tests and build MUST pass using commands
  verified in `AGENTS.md`. Frontend `npm run build` and `npm run lint` MUST pass inside
  `Frontend/`. Every review MUST verify constitution compliance and applicable `BR-xx` rules.
- **Guidance sync:** When constitution principles change, update affected Spec Kit templates,
  installed command guidance, and runtime docs (`AGENTS.md`, `Frontend/PRODUCT.md`,
  `Frontend/DESIGN.md`) in the same change.

## Governance

- **Supremacy:** This constitution supersedes conflicting practices and reference-repository
  patterns. Requirement conflicts are resolved by BRD v3.0 over the PRD and flagged; PRD §14
  open decisions remain unapproved until confirmed by the user.
- **Amendment procedure:** Amendments require a written proposal naming the principle or
  section, the rationale, and affected specs, templates, and guidance. Obtain explicit user
  approval, then update this constitution, the Sync Impact Report, the version line, and all
  affected templates/command guidance in the same change.
- **Versioning policy:** Semantic versioning: MAJOR for backward-incompatible governance
  changes or principle removal/redefinition; MINOR for a new principle or section or material
  expansion of guidance; PATCH for clarifications and wording fixes only. Dates use ISO
  `YYYY-MM-DD`.
- **Compliance review:** Every spec, plan, task list, and implementation review MUST check
  compliance with this constitution. Constitution violations are CRITICAL and block
  acceptance unless explicitly justified in Complexity Tracking and approved by the user.
- **Runtime guidance:** Use `AGENTS.md` for day-to-day conventions, `Frontend/PRODUCT.md`
  for product brief, `Frontend/DESIGN.md` for design tokens/rules, and
  `.specify/memory/constitution.md` for governing principles.

**Version**: 1.0.0 | **Ratified**: 2026-12-22 | **Last Amended**: 2026-12-22
