# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Stack

- **Frontend (fixed by `AGENTS.md`):** React + Vite + TypeScript, Tailwind CSS, shadcn/ui, react-icons, Redux Toolkit. Reference patterns also use TanStack Query for server state, React Router v7 config routes/guards, Formik + Yup, i18next + react-i18next, Framer Motion, Sonner, Chart.js, Axios with `withCredentials: true`.
- **Backend (fixed by `AGENTS.md`):** ASP.NET Core REST API, EF Core, ASP.NET Core Identity, Redis, FluentValidation, MediatR. Dependency direction `Api -> Application -> Domain <- Infrastructure`; Clean Architecture / CQRS patterns from the reference repo. xUnit unit tests; no test project or scaffold exists yet.
- **Source of truth:** `Docs/Final BRD.md` (BRD v3.0) and `Docs/PRD.md` (draft PRD v1.0). BRD wins on conflict. Both are pending client approval.
- **Repository state:** Greenfield. `Frontend/` is scaffolded (see `Frontend/README.md`) with no feature screens yet. `Backend/` and test projects do not exist yet; no CI yet.

## Users

- **Customers:** individual customers and business customers. Business accounts must be approved before accessing B2B purchasing features. Customers browse, search, filter, compare, use the Smart PC Builder, save favorites, manage cart/addresses, check out, track/cancel eligible orders, request returns, contact support, and receive notifications. Authentication is required before completing a purchase; guests may browse and use the cart.
- **Admin:** full administrative access. Creates employee accounts, assigns permissions and permission templates, approves business accounts, manages catalog, customers, branches, warehouses, inventory, promotions, returns, shipping prices, B2B quotations, reports, and system-wide settings.
- **Employees:** internal staff created only by Admin. Access is determined solely by individually assigned permissions; permission templates are reusable shortcuts only and never override actual assignments. Employees cannot grant themselves permissions. Operational areas include orders, inventory/warehouses, physical branch sales, customer support, returns review, invoices, and reports.

## Product Purpose

An integrated commerce and business-operations platform for a computer hardware and accessories retailer in Egypt. It centralizes online storefront sales and physical branch operations with multi-warehouse inventory, payments, simulated shipping, promotions, returns, B2B purchasing, customer support, notifications, reporting, and audit history. Success is defined by BRD objectives `BO-01`–`BO-10`, PRD goals `PG-01`–`PG-10`, and the PRD product-level acceptance checklist, while satisfying the `BR-01`–`BR-22` business rules.

## Positioning

A single Egypt-focused platform replacing fragmented physical-branch, phone, and social-media sales. Its combined mechanism is a bilingual (Arabic/English, RTL) EGP storefront plus an operations workspace with:

- Permission-based employee access enforced server-side (not job-title roles).
- Multi-warehouse stock integrity (Total / Available / Reserved), Cairo-first fulfillment warehouse priority, and concurrency-safe reservation against overselling.
- Smart PC Builder with compatibility validation before adding a build to the cart.
- Manufacturing-defect return workflow (15 days, evidence images, manual review — never auto-approved).
- B2B portal for approved business customers with RFQs, quotations, and three-month installments at one-third of total per month.

## Operating Context

- **Market and currency:** Egypt only (built with future geographic expansion in mind), Egyptian Pound (EGP), Arabic and English.
- **Sales channels being unified:** physical retail branches, warehouses, phone orders, and social media sales.
- **Payments:** Paymob online card payments, Cash on Delivery (COD), and three-month installments for approved business customers only. Individual customers cannot use installments. Payment requests originating outside Egypt must be rejected.
- **Shipping:** Bosta integration is simulated through a Mock Shipping Provider (shipment creation, reference, status updates, tracking); shipping cost comes from the delivery governorate.
- **Documents and messaging:** printable PDF invoices, PDF/Excel report exports, transactional email, and in-app notifications.
- **Approval state:** BRD v3.0 is "Final Review – Pending Client Approval"; PRD v1.0 is a draft derived from it and is not baselined. Changes to approved requirements follow a requirements change process.
- **Mandatory workflow gate (`AGENTS.md`):** No feature may be implemented before a standalone HTML prototype at `Frontend/Prototypes/<feature-slug>.html` is accepted by the user. Prototypes open directly in a browser and show the real flow plus relevant states (mobile/tablet/desktop, `en` and `ar` RTL for customer-facing screens, loading, empty, error, permission-restricted). Arabic PDF versions of both docs also exist in `Docs/`.

## Capabilities and Constraints

- **Confirmed scope (PRD Epics 01–19):** customer accounts/auth; employee and permission management; product catalog management; product discovery (browse, search, filter, details, compare, favorites, recently viewed); Smart PC Builder; cart and checkout; payments (COD, Paymob, installments, refunds, geo-restriction); order management/fulfillment/cancellation/history; inventory and warehouses; physical branch sales with PDF invoice; shipping mock and governorate prices; promotions and coupons; returns; B2B portal; customer support; notifications; reports and exports; audit history; localization and responsive experience.
- **Critical business rules:** Inventory is tracked per warehouse as Total / Available / Reserved. COD orders create no online payment transaction, deduct inventory immediately, and require employee contact and confirmation before fulfillment. Successful online payment auto-confirms payment and order. Payment retries and duplicate notifications must be idempotent. Customers may cancel only until Out for Delivery. Inventory restoration and refunds happen at most once per order. Approved card-paid returns/cancellations require refunds; COD ones do not. Manufacturer/distributor warranty claims are out of scope, though warranty info may be displayed when supplied.
- **Explicitly undecided (PRD §14 — do not treat as approved requirements):** registration fields and identity verification; editable profile fields; comparison limits/layout; search ranking and sorting; low-stock threshold; attribute data types and validation rules; employee account lifecycle (activation/suspension/deactivation); full permission catalog; order status transition matrix and governing permissions; governorate shipping prices; promotion stacking and discount priority; RFQ/quotation fields, validity periods, negotiation rules; installment due dates, overdue handling, collection process; notification preferences and failure behavior; numeric performance/availability/backup/recovery targets; formulas for revenue, net sales, and stock value.

## Brand Commitments

- No existing customer-facing brand name, logo, or identity; "Hardware E-commerce Platform" is only the working project label.
- Customer-facing copy is bilingual: English and **Egyptian Arabic** register for storefront, notifications, and emails.
- No real brand assets or content are available yet.
- **Storefront homepage direction (prototype round, user-chosen):** the user deliberately chose the category-standard canon ("The Usual") over the dealt roll, and named the craft benchmark **Shopify Dawn, Stripe, Linear** — crisp typography, calm spacing, excellent responsiveness and states. Execute the conventional storefront at full commitment, without irony or smuggled quirk.
- **Palette and theme (prototype refinement, user-directed):** the original blue `#2563eb` + cool-slate scheme was rejected as generic AI-default ("100% AI", especially on buttons). The storefront was re-authored as **warm paper + graphite + one signal vermilion** (`#bf3f12` light, `#ff7a3d` ember dark), with a full **dark "after-hours" theme** (OS-preference default, persisted `heg-theme`, header + mobile toggle, no flash). Hardware illustration colours are exempt. Final tokens and rules live in `Frontend/DESIGN.md`.

## Evidence on Hand

- `Docs/Final BRD.md` — BRD v3.0, "Final Review – Pending Client Approval", market/currency/languages Egypt/EGP/Arabic & English, 30 sections.
- `Docs/PRD.md` — PRD v1.0 draft derived from BRD v3.0, 19 epics, user stories with acceptance criteria, `BR-01`–`BR-22`, open decisions §14.
- `Docs/BRD Final arabic.pdf`, `Docs/PRD arabic.pdf` — Arabic PDF versions.
- **Absences:** no code, no scaffold, no tests, no brand assets, no product catalog or pricing data, no imagery, no real content. Prototypes must use clearly labeled placeholder data and must not fabricate claims, testimonials, or benchmarks.

## Product Principles

1. **BRD wins; unapproved decisions stay open.** Never promote PRD §14 open items to approved behavior without asking.
2. **Inventory and money integrity first.** Retries, duplicates, and concurrent purchases must never oversell, double-deduct, double-refund, or restore stock twice.
3. **Explicit, server-enforced permissions.** Access belongs to assigned permissions, never templates, job titles, or client-side guards; audit history identifies the responsible employee.
4. **Prototype, then approve, then build.** Every feature earns its implementation only after an accepted standalone HTML prototype showing the real flow and required states.
5. **Bilingual and responsive by default on customer surfaces.** English and Egyptian Arabic, RTL-aware, working across desktop, tablet, and mobile.

## Accessibility & Inclusion

- Customer-facing experience must support Arabic and English with `dir`/`lang` switching (`rtl`/`ltr`) and desktop/tablet/mobile layouts.
- No numeric accessibility standard (for example WCAG level) is specified in the BRD or PRD; do not claim one as an approved requirement.
