# AGENTS.md

## Repository state
- `Backend/` is scaffolded as a .NET 10 Clean Architecture solution (`Backend/HardwareEcommerce.sln`: `Api -> Application -> Domain <- Infrastructure`, plus `Backend/tests/Application.UnitTests/HardwareEcommerce.Application.UnitTests`). `Frontend/` has the Feature 001 customer registration/sign-in screens implemented under `Frontend/src` (`routes -> pages -> feature components`).
- Verified backend commands (from repository root): `dotnet build Backend/HardwareEcommerce.sln`, `dotnet test Backend/HardwareEcommerce.sln`, single test `dotnet test Backend/HardwareEcommerce.sln --no-build --filter "FullyQualifiedName~OriginValidationMiddlewareTests"`, run `$env:Jwt__SigningKey='<at-least-32-character-dev-secret>'; dotnet run --project Backend/src/Api/HardwareEcommerce.Api` (listens on `http://localhost:5177`; `GET /health` returns `{"status":"ok"}`). Runtime uses SQL Server LocalDB by default and expects Redis at `localhost:6379` for OTP cache/rate limiting. Never commit signing keys, `Auth:CodePepper`, Google or SMTP secrets; supply them via environment variables (`Jwt__SigningKey`, `Auth__CodePepper`, `Google__ClientId`, `Google__ClientSecret`, `Email__Password`) or user-secrets. In Development missing Google credentials are allowed (Google start redirects to the localized sign-in error); outside Development startup throws when credentials/pepper are missing.
- Features implemented: `specs/001-customer-registration-sign-in/` (backend Authentication commands/queries/controllers + xUnit tests; frontend auth pages, guards, account page and checkout eligibility gate). Prototype files remain at `Frontend/Prototypes/` (feature 001 prototype: `customer-registration-sign-in.html`). For Feature 001 the user explicitly instructed `/speckit.implement` across `T001`–`T111`, which was recorded as a waiver of the `T002` blocking approval checkpoint; the written prototype acceptance gate remains mandatory for all future features.
- Verified frontend commands (run inside `Frontend/`): `npm run dev`, `npm run build` (`tsc -b && vite build`), `npm run lint` (oxlint), `npm run preview`.
- Frontend stack versions verified in `Frontend/package.json`: React 19, Vite 8, TypeScript 7, Tailwind CSS v4 via `@tailwindcss/vite` (CSS-first in `src/index.css`, no `tailwind.config.js`), shadcn/ui (`radix-nova`, RTL enabled in `components.json`), Redux Toolkit + React Redux (`src/store`), TanStack Query, react-router, axios, Formik + Yup, i18next + react-i18next, Framer Motion, Sonner, react-icons. TypeScript 7 rejects `baseUrl`; the `@/` alias is configured via `paths` only in `tsconfig.app.json` and `vite.config.ts`. Vite dev server proxies `/api` to `http://localhost:5177`; production build splits vendor code via Rolldown `build.rolldownOptions.output.codeSplitting.groups`.
- Requirements source: `Docs/BRD.md` (BRD v3.0, upstream) and `Docs/PRD.md` (draft derived from BRD v3.0). If they conflict, follow the BRD and flag the PRD mismatch.
- Both documents are pending client approval. PRD §14 lists open product decisions (thresholds, permission catalogue, formulas, promotion stacking, etc.); ask rather than treating guesses as approved requirements.
- Product scope: Egypt-only computer hardware/accessories commerce and operations platform (storefront, admin/employee workspace, B2B), EGP, Arabic + English/RTL, Paymob card payments, simulated Bosta shipping, multiple warehouses, branch sales, reports, and audit history.

## Mandatory prototype gate
- NEVER implement a new feature before a standalone HTML prototype has been accepted by the user. Production frontend/backend code starts only after explicit UI/UX approval. (Feature 001 was implemented only because the user explicitly directed `/speckit.implement` for its tasks; this is a recorded one-off waiver, not a precedent.)
- This gate applies to every feature; if a feature appears to have no UI, confirm the prototype requirement with the user before coding.
- Store prototypes at `Frontend/Prototypes/<feature-slug>.html` (with supporting assets under `Frontend/Prototypes/assets/`), never inside `Frontend/src/` or production app code. Each prototype must open directly in a browser (no build step) and show the real flow plus relevant states: mobile/tablet/desktop, `en` and `ar` RTL for customer-facing screens, loading, empty, error, and permission-restricted states. Product brief and design system live at `Frontend/PRODUCT.md` and `Frontend/DESIGN.md`.
- After delivering a prototype, stop and wait for approval or requested changes before editing app code.
- Use Impeccable for design (https://impeccable.style, https://github.com/pbakaus/impeccable); load its skill if available. Do not fall back to generic/template visual style.

## Fixed layout and stack
- `Frontend/`: React + Vite + TypeScript, Tailwind CSS, shadcn/ui, react-icons, Redux Toolkit.
- `Backend/`: ASP.NET Core REST API, EF Core, ASP.NET Core Identity, Redis, FluentValidation, MediatR.
- Testing: xUnit unit tests live in `Backend/tests/Application.UnitTests/HardwareEcommerce.Application.UnitTests/` (Moq, one test class per authentication use case/validator/rule). Verified commands are recorded above.
- Architecture and code-style references (default branch `develop`):
  - Backend: https://github.com/HamdyCS/TaskManagments — Clean Architecture, CQRS/MediatR, ErrorOr, FluentValidation pipeline, Unit of Work, EF Core/Identity/Redis patterns.
  - Frontend: https://github.com/HamdyCS/task-managments-frontend — pages/routes/hooks/services structure, Redux + TanStack Query split, typed DTOs/endpoints, i18n/RTL, responsive patterns.
- Copy patterns, not domain: the references are task-management apps. Do not import their namespaces, workspace/role model, or task entities; adapt to this BRD and its permission model.

## Domain guardrails (full rules in `Docs/`)
- Accounts: Customer (individual or business), Admin (full access), Employee (only individually assigned permissions; templates are shortcuts only and never override actual assignments). Employees cannot grant themselves permissions; customers cannot access admin functions. Enforce authorization on the server; frontend guards are UX only.
- Purchasing: guests may browse and use the cart, but checkout requires an authenticated customer. B2B features and installments require an approved business account. Installments are 3 monthly payments of one-third each; individuals never get installments.
- Payments: reject payment requests originating outside Egypt. Paymob success auto-confirms payment and order. COD has no online transaction, deducts inventory immediately, and requires employee contact + confirmation before fulfillment. Retries and duplicate Paymob notifications must be idempotent: no duplicate orders, deductions, or financial operations. COD cancellations/returns need no online refund; eligible card-paid orders do.
- Inventory: per-warehouse stock distinguishing Total / Available / Reserved. Validate availability at confirmation and prevent overselling under concurrency. Online fulfillment picks Cairo warehouses first, then the nearest warehouse to Cairo with stock. Cancellation restores deducted stock exactly once. Transfers keep total stock unchanged; damaged stock is recorded separately.
- Orders: unique order number; statuses are Pending, Confirmed, Processing, Ready for Shipping, Shipped, Out for Delivery, Delivered, Cancelled, Returned; keep status history. Customers may cancel only until Out for Delivery.
- Returns: manufacturing defects only, reported within 15 days, reviewed by Customer Support, never auto-approved; manufacturer/distributor warranty claims are out of scope.
- Shipping: cost comes from the delivery governorate; Bosta integration is a mock/simulation, not a live provider.
- Traceability: record important operations in audit history with the responsible employee identifiable.
- Done means the relevant PRD user-story acceptance criteria and `BR-xx` rules are satisfied.

## Backend conventions (match reference unless a documented decision differs)
- Dependency direction: `Api -> Application -> Domain <- Infrastructure`; `Domain` has zero external dependencies.
- Organize use cases under `Application/Features/<Area>/commands/<UseCase>/` and `.../queries/<UseCase>/`, with request record, handler, FluentValidation validator, and DTO as applicable. Reads belong under `queries/` even if a reference example is misplaced.
- Handlers return `ErrorOr<T>` for expected failures. Controllers stay thin: read request/auth context, call `IMediator.Send`, and map with `Match(...)`; failures become RFC 7807 Problem Details (`ToProblemDetailsObjectResult()`).
- FluentValidation runs through the MediatR `ValidationBehavior` pipeline; do not duplicate validation manually in controllers.
- Persistence goes through `IUnitOfWork` (repositories exposed as properties), never repositories injected directly into handlers. Use UoW transactions for multi-step stock/order/payment writes. EF configurations and migrations live in Infrastructure.
- Enforce permissions with server-side policies/requirement handlers (the reference `Api/Polices` pattern, adapted to permission claims), not job-title roles.
- Reference baseline also uses SQL Server, .NET 10, Mapster, Serilog, API versioning, rate limiting, and JWT access/refresh tokens in HttpOnly cookies. Reuse only when consistent with decisions made during scaffolding; keep secrets out of committed settings.

## Frontend conventions (match reference unless a documented decision differs)
- Flow: `routes -> pages -> feature components`. Shared primitives live in `components/ui` (use shadcn/ui rather than copying the reference's hand-rolled primitives); group feature components under `components/<feature>/`; keep API DTOs separate from UI types.
- Separate state: TanStack Query for server state (query keys, mutations, invalidation); Redux Toolkit for client/session/UI state (auth user, theme, language, UI selections). Reference API layer uses Axios instances with `withCredentials: true` and a single-flight 401 refresh queue; keep endpoint builders centralized (`src/config.ts`).
- Reference also uses React Router v7 config routes/guards, Formik + Yup, i18next + react-i18next, Framer Motion, Sonner, and Chart.js. Reuse these patterns instead of adding competing libraries.
- Styling: Tailwind CSS variables/theme tokens and shadcn/ui; avoid hardcoded palette values. Icons come from `react-icons`.
- Every user-facing string goes through i18next with both `en` and `ar` translations; switching language updates `dir` (`rtl`/`ltr`) and `lang`. Customer-facing screens must work on desktop, tablet, and mobile.
- Match reference naming: `PascalCase.tsx` components/pages (`XxxPage.tsx`), `useSomething` hooks, per-feature route configs, and per-feature translation namespaces. Keep components small and single-responsibility.
