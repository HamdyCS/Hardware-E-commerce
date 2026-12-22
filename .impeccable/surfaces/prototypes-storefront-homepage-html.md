---
version: 1
slug: "prototypes-storefront-homepage-html"
primary_target: "Frontend/Prototypes/storefront-homepage.html"
related_targets: []
---

# Surface brief — Storefront Homepage

- **Target:** `Frontend/Prototypes/storefront-homepage.html` (mandatory prototype gate, `AGENTS.md`); standalone HTML, no build step, browser-openable.
- **Mode:** Persuade · **Audience:** Egyptian customers, guest and signed-in, English + Arabic equal, responsive desktop/tablet/mobile, OS-aware light/dark theme (warm paper daytime counter, warm graphite after-hours counter).
- **Confirmed primary jobs:** browse a category *and* search a specific part.
- **Outcome and proof:** Within one viewport the visitor knows the shop stocks the thing, what it costs in EGP, and whether it is available, then commits to a route (category, search result, featured part). Only this product can prove: per-warehouse availability from multi-warehouse inventory (Available vs Reserved, fulfilling warehouse named, Cairo-first fulfillment) next to the EGP price — never a decorative "In Stock" badge.
- **Gaming Builds:** confirmed as predefined PC configurations shown as bill-of-materials tables with combined totals (not prebuilt single products).
- **Scope:** announcement bar, header with search, split hero with featured part visual/price/stock, 15-category stock index, featured products, ranked best sellers, new arrivals, BOM offers, gaming-build BOM tables, brands with part counts, recently viewed (dimmed), footer; en + ar RTL; mobile/tablet/desktop; loaded, loading, empty, error, guest/signed-out, signed-in states, and a B2B portal approval-gate state.
- **Untouched:** cart page, product detail, checkout, admin homepage-section management. Guests browse and may use the cart; checkout is an auth link/dialog, never a dead button. B2B is a portal link with an approved-business-account gate.
- **Anti-goals:** fabricated claims, testimonials, benchmarks, or review counts; decorative "In Stock" badges; dead buttons; untranslated strings; generic gradient/glass effects; dark-tech gimmicks.
- **Data ranges:** 15 categories; 0–12 items per rail; 1–4 warehouses; EGP with thousands separators; product names up to ~70 chars; first visit: recently viewed empty + signed out; empty stock rows keep a clear zero state; error renders inline alert + retry while page stays legible; all demonstration data is authored and labelled synthetic.
- **Constraints and open decisions:** RTL mirrors the whole layout; EGP and numeric values stay readable in LTR; Arabic strings use Egyptian Arabic register. Admin-controlled section order is deferred — prototype shows one order. No numeric performance/accessibility targets are approved.

## Direction contract

- **THESIS:** A clean, conventional Egyptian computer-hardware storefront that wins on clarity rather than novelty: EGP price, per-warehouse Available vs Reserved stock, and a named fulfilling warehouse are visible before any buy decision, refusing both decorative in-stock badges and gimmicky tech-store theatrics.
- **OWN-WORLD:** Warm paper ground `#ffffff` light (warm graphite `#131110` dark), graphite ink `#171512`, warm stone lines `#e7e1d6` and warm panels `#f7f4ee` / `#f4f0e9`, one confident signal vermilion `#bf3f12` light / ember `#ff7a3d` dark for actions, links, focus rings, and flags; Inter for Latin UI, Readex Pro for Arabic, rounded-14–22px cards, product-object illustration scenes, restrained soft depth and crisp state feedback. Hardware illustration colours are exempt.
- **STORY:** The visitor sees the featured GPU with its EGP price and Cairo-first stock split, searches or picks from all 15 categories, checks featured parts, ranked best sellers, new arrivals, BOM offers and gaming-build BOM tables, then adds to cart or reaches the B2B approval gate; guests are routed to sign-in only at checkout.
- **FIRST VIEWPORT:** Graphite announcement bar (`Free delivery over EGP 5,000 · Egypt only · Prices in EGP` + EN/العربية), 68px nav with HardwareEG mark, five links, search field + Search button, Sign in, Cart (2) and a theme toggle; warm stone `#f7f4ee` split hero (1.05fr/.95fr, 22px radius) with 50px headline "Computer parts, delivered across Egypt", two CTAs, and a framed GPU visual with a floating EGP 39,990 price card; then the eight equal category tiles with real stock counts.
- **FORM:** Canon pick "The Usual" (category standard e-commerce) chosen by the user over the dealt roll; seed reference `seed:ddcb214f4a278163`; chosen composition sketch `.impeccable/mocks/decision/canon.html`; code-led build; craft benchmark Shopify Dawn, Stripe, Linear.
- **FINISH:** "unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance"
