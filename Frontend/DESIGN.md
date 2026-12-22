---
name: HardwareEG Storefront
description: Warm paper, graphite, and one signal vermilion Egyptian computer-hardware storefront — light counter by day, warm graphite after hours.
colors:
  paper: "#ffffff"
  panel: "#f7f4ee"
  panel-2: "#fbf9f5"
  well: "#f4f0e9"
  ink: "#171512"
  ink-2: "#3d372f"
  muted: "#6a6055"
  line: "#e7e1d6"
  line-strong: "#cfc6b7"
  accent: "#bf3f12"
  accent-deep: "#9a300b"
  accent-ink: "#a8370a"
  accent-soft: "#f8e9e0"
  accent-line: "#e8c4b2"
  accent-wash: "#fcf0e5"
  hero-ground: "#f8eddf"
  bar: "#171512"
  bar-strong: "#ffffff"
  bar-hover: "rgba(255,255,255,.10)"
  bar-line: "rgba(255,255,255,.14)"
  dark-ground: "#131110"
  dark-surface: "#1a1714"
  dark-panel: "#221e19"
  dark-panel-2: "#171412"
  dark-well: "#26211c"
  dark-ink: "#f2ede6"
  dark-ink-2: "#d2c9be"
  dark-muted: "#a79c8f"
  dark-line: "#2e2822"
  dark-line-strong: "#463e35"
  dark-accent: "#ff7a3d"
  dark-accent-deep: "#ff9463"
  dark-accent-ink: "#ffb08a"
  dark-accent-soft: "#2b1d15"
  dark-accent-line: "#4a2c1d"
  dark-accent-wash: "#221912"
  dark-hero-ground: "#241c15"
  dark-bar: "#0e0c0b"
  success: "#1e6b43"
  success-soft: "#e6f2ea"
  warning: "#8a5b00"
  warning-soft: "#faf0d8"
  danger: "#a3231f"
  danger-soft: "#fbeae8"
  toast-ok: "#86efac"
  toast-warn: "#fcd34d"
  skeleton-from: "#efe9df"
  skeleton-to: "#fbf9f5"
typography:
  display:
    fontFamily: "Inter, Readex Pro, system-ui, sans-serif"
    fontSize: "clamp(2.125rem, 3.6vw, 3.125rem)"
    fontWeight: 800
    lineHeight: 1.05
    letterSpacing: "-0.035em"
  headline:
    fontFamily: "Inter, Readex Pro, system-ui, sans-serif"
    fontSize: "1.375rem"
    fontWeight: 700
    lineHeight: 1.25
    letterSpacing: "-0.02em"
  title:
    fontFamily: "Inter, Readex Pro, system-ui, sans-serif"
    fontSize: "0.9375rem"
    fontWeight: 700
    lineHeight: 1.3
    letterSpacing: "-0.01em"
  price:
    fontFamily: "Inter, Readex Pro, system-ui, sans-serif"
    fontSize: "1.0625rem"
    fontWeight: 800
    lineHeight: 1.2
    letterSpacing: "-0.02em"
  body:
    fontFamily: "Inter, Readex Pro, system-ui, sans-serif"
    fontSize: "0.875rem"
    fontWeight: 400
    lineHeight: 1.5
    letterSpacing: "0em"
  body-small:
    fontFamily: "Inter, Readex Pro, system-ui, sans-serif"
    fontSize: "0.75rem"
    fontWeight: 400
    lineHeight: 1.5
    letterSpacing: "0em"
  label:
    fontFamily: "Inter, Readex Pro, system-ui, sans-serif"
    fontSize: "0.75rem"
    fontWeight: 600
    lineHeight: 1.3
    letterSpacing: "0.05em"
rounded:
  sm: "8px"
  control: "10px"
  md: "12px"
  tile: "14px"
  lg: "16px"
  panel: "18px"
  xl: "22px"
  pill: "99px"
spacing:
  xs: "4px"
  sm: "8px"
  md: "12px"
  lg: "16px"
  xl: "24px"
  2xl: "32px"
  3xl: "48px"
  section: "30px"
components:
  button-primary:
    backgroundColor: "{colors.accent}"
    textColor: "#ffffff"
    rounded: "10px"
    padding: "12px 20px"
  button-primary-dark:
    backgroundColor: "{colors.dark-accent}"
    textColor: "#1a120d"
  button-primary-hover:
    backgroundColor: "{colors.accent-deep}"
    textColor: "#ffffff"
  button-ghost:
    backgroundColor: "{colors.paper}"
    textColor: "{colors.ink}"
    rounded: "10px"
    padding: "12px 20px"
  button-dark:
    backgroundColor: "{colors.ink}"
    textColor: "{colors.paper}"
    rounded: "10px"
    padding: "12px 20px"
  button-small:
    backgroundColor: "{colors.accent}"
    textColor: "#ffffff"
    rounded: "{rounded.sm}"
    padding: "6px 10px"
  search-field:
    backgroundColor: "{colors.panel}"
    textColor: "{colors.ink}"
    rounded: "10px"
    padding: "11px 12px"
    height: "44px"
  theme-toggle:
    backgroundColor: "{colors.panel-2}"
    textColor: "{colors.ink-2}"
    rounded: "10px"
    padding: "7px 10px"
  category-tile:
    backgroundColor: "{colors.paper}"
    textColor: "{colors.ink}"
    rounded: "14px"
    padding: "14px 8px 12px"
  product-card:
    backgroundColor: "{colors.paper}"
    textColor: "{colors.ink}"
    rounded: "{rounded.lg}"
  status-pill:
    backgroundColor: "{colors.accent-soft}"
    textColor: "{colors.accent-ink}"
    rounded: "{rounded.pill}"
    padding: "2px 7px"
  brand-tile:
    backgroundColor: "{colors.paper}"
    textColor: "{colors.ink}"
    rounded: "14px"
    padding: "16px 12px"
---

# Design System: HardwareEG Storefront

## Overview
**Creative North Star: "The Well-Lit Parts Counter"**

The storefront reads like a well-run Egyptian computer-hardware counter: warm paper under clean daylight, graphite ink, and a single burnt-vermilion signal for every action. The facts a buyer needs — EGP price, per-warehouse Available vs Reserved units, and the warehouse that will fulfill — sit next to each other before any buy button. After sunset the same counter switches to its warm graphite **after-hours** theme: the paper inverts to deep charcoal, the ink to warm off-white, and the signal heats up to ember orange. Both themes keep the same structure, spacing and hierarchy; only the light changes.

Direction: the canon storefront category standard ("The Usual", composition sketch `../.impeccable/mocks/decision/canon.html`) executed with full commitment, held to the craft bar of Shopify Dawn, Stripe, and Linear — but its palette was deliberately re-authored away from the generic cool-slate + electric-blue SaaS scheme toward warm paper, graphite, and industrial signal orange.

Color does no decorative work. Paper is the ground; warm stone (`#f7f4ee`, `#fbf9f5`, `#f4f0e9`) separates panels, thumbs, and sticky footers; a signal-tinted warm wash sets the hero stage (`#f8eddf`) and offer-card headers (`#f8e9e0`) apart from ordinary neutral panels; graphite ink anchors the announcement bar, footer, flags, and depth; signal vermilion (`#bf3f12`) appears only where the visitor can act or where a state is primary. Status meaning is always paired with text (Available/Reserved counts, "Sold out", "Only N left"), never color alone.

This system was captured from the homepage prototype (`Prototypes/storefront-homepage.html`, `Prototypes/assets/storefront-homepage.css`, `Prototypes/assets/storefront-homepage.js`, all under `Frontend/`); the production React build inherits these tokens and rules. Product-object illustrations keep their own hardware colours (blue PCBs, silver shrouds, green boards) because they depict physical products, not UI chrome.

**Key Characteristics:**
- Paper-white ground in light, warm graphite ground in dark — never cool blue-slate, never pure black.
- One signal accent (vermilion `#bf3f12` light / ember `#ff7a3d` dark) for actions, links, focus rings, flags, and the "first / fulfilling" warehouse.
- The primary button carries the signal; the announcement bar, footer, product flags, and cart badge are graphite.
- Inter for Latin UI, Readex Pro for Arabic with letter-spacing zeroed and the whole grid mirrored RTL.
- Bordered, near-flat cards that lift softly only on hover or when floating (drawers, modals, toasts).
- A visible light/dark toggle in the header and mobile menu; preference persists and defaults to the OS.
- Numbers and EGP amounts always isolated LTR and tabular; every sample value carries a visible sample marker.

## Colors
A warm-neutral storefront palette with a single signal hue and three semantic status hues, defined twice: light (paper) and dark (after-hours) via `:root` and `html[data-theme="dark"]` tokens.

### Primary (Signal)
- **Signal Vermilion** (`#bf3f12` light · `#ff7a3d` dark): primary buttons, Add to cart, search submit, focused borders/rings, links (text uses the ink-safe step below), active category chips, New flags, offer tags, fulfilling-warehouse stock bars, logo mark. Also the global `::selection` background. Hover deepens to `#9a300b` in light and brightens to `#ff9463` in dark.
- **Signal Ink** (`#a8370a` light · `#ffb08a` dark): text-safe accent for links, inline underline affordances, offer tags, build category micro-labels, "Cairo first" tag text, hovered category icons. Clears 6.5:1 on paper, 9.3:1 on dark panel, 5.7:1 on the light hero ground and 5.5:1 on Signal Soft.
- **Signal Soft** (`#f8e9e0` light · `#2b1d15` dark): offer-card header grounds, tinted pills and tags (offer tag, "Fulfilling" warehouse tag, first-warehouse price chip, build category labels), hovered category icon tiles.
- **Signal Line** (`#e8c4b2` light · `#4a2c1d` dark): tinted hover borders on tiles/chips, offer-header dividers and offer-tag borders, the search-results panel border.
- **Signal Wash** (`#fcf0e5` light · `#221912` dark): the lightest vermilion-inflected wash — search-results panel ground, hovered category tiles, "More categories" chip hover. Delegates to `--accent-wash`.

### Neutral — Light ("paper")
- **Paper Ground** (`#ffffff`): page ground, header, cards, drawer and modal surfaces.
- **Hero Ground** (`#f8eddf`): the warm signal-washed ground of the hero panel only.
- **Warm Panel** (`#f7f4ee`): search field, icon tiles, skeletons, drawer/modal inline notes.
- **Warm Panel 2** (`#fbf9f5`): cart drawer footer, build footer, recently-viewed cards and empty wells, theme button fill.
- **Thumb Well** (`#f4f0e9`): product thumbnail wells and category art panels.
- **Graphite Ink** (`#171512`): primary text, announcement bar, footer, dark button, product flags, toast surface, cart count badge.
- **Ink 2** (`#3d372f`): secondary text, nav links, ghost-button labels, body copy in tables and notes.
- **Muted Stone** (`#6a6055`): helper text, labels, placeholders, sublines, metadata. Clears 6.1:1 on paper, 5.6:1 on `#f7f4ee`, 5.5:1 on `--accent-wash` and 5.3:1 on the hero ground.
- **Hairline Line** (`#e7e1d6`): card, tile, input, table and section borders; cell dividers.
- **Strong Line** (`#cfc6b7`): ghost-button and input borders, dashed empty-state borders, static separators, zero-stock bar fills.

### Neutral — Dark ("after hours")
- **Graphite Ground** (`#131110`), **Surface** (`#1a1714`), **Panel** (`#221e19`), **Panel 2** (`#171412`), **Thumb Well** (`#26211c`).
- **Hero ground** (`#241c15`) and **offer header ground** (`#2b1d15`, `--accent-soft`): ember-inflected charcoal steps above Surface/Panel so the hero and offer cards read as warm branded zones without becoming orange.
- **Paper Ink** (`#f2ede6`), **Ink 2** (`#d2c9be`), **Muted** (`#a79c8f`, 7:1 on ground, 6.2:1 on Panel, 6.2:1 on the dark hero ground).
- **Lines**: `#2e2822`, strong `#463e35`.
- **Bar** (`#0e0c0b`): slightly deeper than the ground so the announcement bar and footer still read as separate surfaces.
- **Action text on ember**: `#1a120d` (dark text on the bright `#ff7a3d` fill) — contrast 7.2:1, far above white-on-orange.

### Status
- **Available Green** (`#1e6b43` / soft `#e6f2ea` light · `#6ed39a` / soft `#152720` dark): in-stock dots, "Only N left" savings text, availability copy.
- **Low/Caution Gold** (`#8a5b00` / soft `#faf0d8` light · `#e7b54d` / soft `#2a2213` dark): low-stock labels and warning inline notes; the low-stock dot uses `#c07a00` light / `#f0c163` dark. Kept gold-leaning so it never reads as the vermilion action.
- **Danger Crimson** (`#a3231f` / soft `#fbeae8` light · `#ff8b7e` / soft `#2c1815` dark): error alert banner, out-of-stock dot and labels, destructive remove hover, error copy. Ink variants (`--danger-ink`) keep text legible on the danger-soft ground.
- **Bar ink** (`#d9d1c6`, muted `#a79c8f`, accent `#f0a181` light · `#c9c0b4`, `#9a8f83`, `#ffa987` dark): announcement bar and footer on the graphite/dark bar. Bar text emphasis and hover use **Bar Strong** (`--bar-strong: #ffffff`, both themes), hover fills use `--bar-hover` (`rgba(255,255,255,.10)` light / `.08` dark), and the footer divider uses `--bar-line` (`rgba(255,255,255,.14)` light / `.12` dark). No component hardcodes `#fff`; text on the bar resolves through these tokens.

### Prototype-local tokens
All prototype-specific surfaces are named tokens in `:root` / `html[data-theme="dark"]`, so a future theme swap only edits token blocks:
- **Bar group:** `--bar-bg`, `--bar-ink`, `--bar-muted`, `--bar-accent`, `--bar-strong`, `--bar-hover`, `--bar-line` — shared by topbar and footer.
- **Hero & focus:** `--hero-ground` (`#f8eddf` / `#241c15`), `--ring` (`rgba(191,63,18,.18)` / `rgba(255,122,61,.26)`) for the search focus-within halo and secondary focus rings.
- **Action & status:** `--action`, `--action-hover`, `--action-ink` mirror the signal fill and readable text on it (`#ffffff` light / `#1a120d` dark); `--ok`, `--ok-bg`, `--ok-ink`; `--warn`, `--warn-bg`, `--warn-ink`, `--warn-dot`; `--danger`, `--danger-bg`, `--danger-ink`, `--danger-line`, `--danger-chip`.
- **Overlays & state:** `--scrim` / `--scrim-strong` (drawer / modal backdrops), `--toast-ok` / `--toast-warn` (toast icons sitting on the ink pill: `#86efac` / `#fcd34d` light, `#1e6b43` / `#8a5b00` dark), `--sk-a` / `--sk-b` (skeleton sweep), and shadow tokens `--shadow-sm/md/lg/hover/hover-sm`.

### Named Rules
**The One Signal Rule.** Vermilion (`#bf3f12` light, `#ff7a3d` dark) is the only accent hue; hover deepens to `#9a300b` in light and brightens to `#ff9463` in dark. Nothing decorative competes with it — no blue, purple, teal, or gradient accents. (Hardware illustration colours are exempt: they depict products.)

**The Paper-to-Graphite Rule.** The page ground is warm paper `#ffffff` in light and warm graphite `#131110` in dark — never cool slate, never pure `#000`. Panels step warm stone upward in light and warm charcoal upward in dark, while the hero (Hero Ground) and offer headers (Signal Soft) carry a vermilion-inflected warm wash so branded zones separate from neutral panels. The announcement bar, footer, and cart badge are always the darkest/most contrasted bar surface, in both themes.

**The Named-Status Rule.** Stock state is never color alone: every dot sits next to text ("Available", "Reserved", "Sold out", "Only N left", warehouse name).

**The After-Hours Rule.** Dark mode is a light swap, not a second design. Layout, spacing, radii and hierarchy never change. On dark, the signal brightens to ember, button text flips to dark ink, shadows deepen to pure black, and dark hardware artwork gets a faint warm rim so product objects never disappear into the well.

## Typography
**Display / Body Fonts:** Inter (self-hosted variable, weights 100–900) for Latin UI; Readex Pro (self-hosted variable, Arabic and Latin) for Arabic. When `html[lang="ar"]` is active the body stack switches to `"Readex Pro", "Inter", system-ui, sans-serif`, `dir="rtl"` is set, and all letter-spacing is forced to `0` so Arabic joins correctly.

Inter carries crisp, slightly negative tracking on large and numeric text for a Linear-like calm; Readex Pro carries the same geometric clarity in Arabic. Numbers and EGP amounts (prices, stock counts, counts, table amounts, totals) are always LTR-isolated and tabular (`.num`, `unicode-bidi: isolate`, `font-variant-numeric: tabular-nums`), including inside RTL layouts.

The type scale is rem-based on `html{font-size:100%}` (16px default), so OS and browser text-size preferences scale every label. **Functional microcopy never goes below `0.75rem` (12px)**; only artwork-internal SVG glyphs and the visually hidden `.sr-only` text sit outside that floor.

### Hierarchy
- **Display** (800, `clamp(2.125rem, 3.6vw, 3.125rem)`, 1.05, −0.035em, max 13ch): hero headline only; drops to `2rem` on mobile, 18ch measure.
- **Headline** (700, `1.375rem`, 1.25, −0.02em; `1.1875rem` mobile): section headings ("Shop by category", "Best sellers", etc.).
- **Title** (700, `0.9375rem`, 1.3, −0.01em): offer, build, and modal headings; card product titles are 600 at `0.8125rem` with 1.35 line-height and two-line clamp.
- **Price** (800, `1.0625rem`, 1.2, −0.02em; quick view `1.5625rem`; hero price card `1.1875rem`; offer/build totals `1.125–1.1875rem`): every EGP amount; struck-through "was" prices are `0.75rem` muted.
- **Body** (400, `0.875rem`, 1.5): base copy; hero lede rises to `0.9375rem`/1.6 in muted stone, capped at 46ch.
- **Body Small** (400/600, `0.75–0.8125rem`, 1.4–1.5): table cells, list rows, drawer items, footer links, notes, metadata. `0.75rem` (12px) is the floor for all functional text; previously smaller labels, flags, chips, stock lines, table headers, cart metadata, and footer links were raised to it.
- **Label** (600, `0.75rem`, 1.3, 0.05em, uppercase): brandline above card titles; footer column headings are `0.75rem` uppercase 0.07em in `--bar-strong` on the bar.
- **Micro exceptions:** the review-only state bar (`#protoBar`, tooling chrome not storefront UI) also uses `0.75rem`; hardware-art SVG `<text>` stays at illustration scale.

## Layout
A centered 1440px maximum shell (`.wrap`) with 48px inline padding, tightening to 32px at ≤1120px and 16px at ≤600px. Content is a single vertical column with 16px grid gutters (12px on mobile) and 30px section-head rhythm.

- **Top announcement bar:** 44px minimum, full-bleed graphite bar, flex row: message + truck icon start, language toggle end (44px hit area).
- **Sticky header:** 68px (`--nav-h`), surface ground, hairline bottom border: logo → five nav links → search (flex, max 430px, pushed right) → Sign in → Cart → **Theme toggle** → menu button (mobile). The theme toggle is a bordered icon+label control ("Dark" with a moon in light mode, "Light" with a sun in dark); its icon crosses over with a short rotate/scale and the label drops below 1280px. Mobile menu adds an "Appearance" row at the end.
- **Hero:** two-column `1.05fr / 0.95fr`, 36px gap, 36px 40px padding, 22px radius, Hero Ground (`#f8eddf` light / `#241c15` dark) with a hairline border, min-height 320px. Copy column: display headline → lede → two CTAs → sample-data note. Visual column: 300px surface stage holding the GPU art with a floating price card anchored bottom-end (14px inset, ≤304px wide) that carries name, EGP price, "Available" count, and per-warehouse chips behind a dashed ticket-perforation rule (with Cairo first in vermilion).
- **Category index:** 8 equal columns on desktop for 8 tiles, then a "More categories" row of 7 count chips; 4 columns ≤1120px; 2 columns ≤600px with horizontal tile anatomy.
- **Product grids (featured / best sellers / new arrivals / results):** 4 columns desktop → 3 ≤1120px → 2 ≤900px → 1 ≤600px. Search results reuse the card grid inside a vermilion-washed bordered panel.
- **Offers & Gaming Builds:** 3 columns → 2 ≤1120px → 1 ≤600px. Builds are real `<table>` bill-of-materials with Part / Warehouse stock / Price columns (explicit `role="table"` / `row` / `cell` semantics retained when CSS reflows it). At ≤480px each table row stacks into a two-line grid: part full-width on line 1, stock message and end-aligned price side by side on line 2, so the price column never clips at 320px in either locale; the `<thead>` stays available to assistive tech as a visually hidden header row.
- **Brands:** 6 columns → 4 ≤1120px → 2 ≤600px.
- **Recently viewed:** 4 columns → 2 ≤900px → 1 ≤600px; the grid opens on a dashed Panel 2 empty state until items exist.
- **Footer:** bar ground, 4-column grid (`1.5fr 1fr 1fr 1fr`), brand block + 3 link columns, legal bottom row.

**Breakpoints in code:** `1280px` (theme label collapses), `1120px` (tablet density), `900px` (nav collapses to hamburger + full-width search row, hero stacks, grids step down), `600px` (mobile: 16px gutters, icon-only header actions, horizontal category tiles, price card docks below GPU art instead of floating, 44px minimum touch targets across header, cart, chips, add buttons, footer links, and prototype controls), `480px` (build BOM rows stack part over stock + price, quick-view warehouse rows wrap their bar to a full-width line).

## Elevation & Depth
Resting surfaces are bordered, not shadowed; depth appears only as feedback or as a layer above content. Shadows are warm-ink tinted (`rgba(23,21,18,…)` in light) and switch to deeper black (`rgba(0,0,0,…)`) in dark. Always a y-offset with soft blur — never zero-offset colored halos.

**Shadow Vocabulary**
- **Hairline lift** (`--shadow-sm`: `0 1px 2px rgba(23,21,18,.06)` light · `0 1px 2px rgba(0,0,0,.40)` dark): hero visual stage, mobile docked price card.
- **Floating card** (`--shadow-md`: `0 8px 20px rgba(23,21,18,.10)` light · `0 8px 20px rgba(0,0,0,.45)` dark): hero price card on desktop, mobile menu, prototype state bar, drawer.
- **Overlay layer** (`--shadow-lg`: `0 18px 35px rgba(23,21,18,.18)` light · `0 18px 35px rgba(0,0,0,.55)` dark): search suggestions, cart drawer, modals, toast.
- **Hover lift:** cards and category tiles translate up 1–2px and gain `--shadow-hover` (`0 10px 24px rgba(23,21,18,.09)`) or `--shadow-hover-sm` (`0 6px 16px rgba(23,21,18,.07)`); product art lifts `translateY(-2px) scale(1.02)` on card hover. In dark, both hover shadows go to black.
- **Scrims:** drawer scrim `rgba(23,21,18,.46)` with 1px blur, modal scrim `rgba(23,21,18,.52)` with 2px blur; in dark `rgba(5,4,3,.66/.72)` with slightly stronger blur.

**The Quiet Lift Rule.** If it rests on the page it is bordered, not shadowed. Elevation is earned only by hover feedback and by floating layers above the page.

## Shapes
Rectilinear retail geometry with generously rounded containers on a fixed radius ramp plus full pills: **8px** for small controls and tags (qty buttons, remove button, logo mark, flags, small badges, `.btn-sm`, skeleton bars), **10px** for primary/ghost buttons, search group and submit segment, inputs, icon buttons, theme toggle, modal close, and quantity steppers, **12–14px** for price cards, offer/build inner tiles, inline notes, quick-view stock panels, category/brand tiles, suggestion dropdown, alerts, and prototype panel, **16px** for product cards, offer/build cards, hero visual, and skeleton cards, **18px** for the modal panel, search-results panel, and mobile hero, and **22px** for the desktop hero container; `99px` (and `50%`) for pills, badges, and dots. Total canonical set: `8 / 10 / 12 / 14 / 16 / 18 / 22 / 99px`.

Borders are 1px Hairline Line on every card, tile, table header, and divider; 1px Strong Line on ghost buttons, inputs, theme toggle, and dashed empty-state boxes. Status dots are 6px circles; warehouse stock bars are 5px rounded tracks; thumbnails are flat Warm Panel wells (124px desktop, 150px mobile) with no inner border. The product-object art is authored inline SVG with a soft `drop-shadow`; flags sit over the thumb top-start with 6px radius. There are no hard offset shadows, no glassmorphism, no gradient text, and no clip-path decoration.

## Dark Mode
Dark mode is a first-class token set, not a filter:
- **Activation:** the `<head>` runs a tiny blocking inline script that picks `localStorage['heg-theme']` if present, else `prefers-color-scheme: dark`, and sets `data-theme` on `<html>` before first paint (no flash). The toggle writes the same key and updates `<meta name="theme-color">` to match the active bar surface (`#171512` light / `#0e0c0b` dark; the static HTML default is `#171512`, synced through `applyThemeUI()`). Reviewers can also force a theme with `?theme=light` or `?theme=dark`.
- **`color-scheme`:** declared `light dark` in the meta and set per theme in CSS so native controls, scrollbars, and form widgets follow.
- **Toggle anatomy:** `#themeBtn` (header) and `#menuThemeBtn` (mobile menu) plus a Light/Dark pair inside the review-only prototype state bar. Icons are authored SVGs (`#i-sun`, `#i-moon`) crossed over in a `.theme-ic-wrap` grid with opacity/rotate transitions, disabled under `prefers-reduced-motion`. Accessible name and title describe the destination ("Switch to dark mode" / "Switch to light mode"); Arabic equivalents included.
- **Art treatment:** on dark, product-art SVGs receive a warm rim (`drop-shadow(0 0 1.5px rgba(255,255,255,.20))`) plus deeper drop shadows so graphite hardware stays legible on `#26211c` wells; sold-out art stays desaturated at 45% opacity.
- **Motion:** `body` and the header ease background/color over 0.25s when the theme changes; everything else swaps instantly to avoid transition noise. Under `prefers-reduced-motion: reduce`, one consolidated CSS block (end of the stylesheet) removes every animation, transition, hover lift, and product-art nudge, forces `html{scroll-behavior:auto}`, and JS scroll helpers (`applyFilter`, `scrollToId`) read `matchMedia('(prefers-reduced-motion: reduce)')` to choose `behavior:'auto'` instead of `'smooth'`.

## Components
**Buttons** — confident, flat, single-purpose.
- Primary (`.btn-primary`): Signal Vermilion fill, white `0.875rem`/600 text, 10px radius, 12px 20px padding, 8px gap for icons; hover `#9a300b`; active translates 1px down; disabled 50% opacity and no transform. In dark: ember `#ff7a3d` fill with `#1a120d` text, hover `#ff9463`.
- Ghost (`.btn-ghost`): surface fill, 1px Strong Line border, ink text; hover muted border + Panel 2 fill.
- Dark (`.btn-dark`): ink fill, paper text; hover `#2b2620`.
- Small (`.btn-sm`): 8px 14px padding, `0.8125rem` text, 8px radius.
- Inline Add (`.add-btn`): Signal Vermilion, `0.75rem`/700, 8px radius, 6px 10px padding, min 40px desktop / 44px on mobile; disabled state uses Warm Panel fill with muted text ("Sold out").
- Text link (`.link-btn`): Signal Ink `0.8125rem`/600 with 15px arrow that nudges 3px on hover (mirrored in RTL), underline on hover, 44px minimum hit height.

**Chips & Pills** — compact status carriers. Offer tags use a surface ground with a Signal Line border and Signal Ink `0.75rem`/600 text in a 99px-radius pill; price-card warehouse chips are `0.75rem`/600 with 8px radius, hairline border, Panel 2 fill, and a vermilion-tinted "first" (Cairo) variant; category "more" chips are 99px pills on Panel 2 with vermilion-tinted hover (`0.75rem`, 44px min height on mobile); product flags are `0.75rem`/700 paper-on-ink, signal-fill for New, or outlined surface for neutral.

**Top Announcement Bar & Header** — full-bleed graphite bar (`--bar-ink` `0.75rem` text, truck icon `--bar-accent`, language toggle with `--bar-hover` fill and `--bar-strong` text) above a surface sticky 68px nav with 1px bottom border. Nav links are `0.875rem`/500 Ink 2 with a 2px signal underline that scales from center on hover/focus. Search is a Warm Panel ground input group with a signal submit segment (submit styling scoped to `.nav-search > button[type="submit"]` so injected suggestion buttons never inherit it); focus-within flips it to surface with a signal border and a 3px `--ring` halo. Header actions are `0.8125rem`/600 Ink 2 icon-buttons with 44×44 minimum targets and Warm Panel hover; the cart carries a 20px ink count badge (paper text). The theme toggle sits in a bordered 10px-radius control using Panel 2 fill. Suggestions drop below in a surface 14px-radius card (40px thumbs, `0.8125rem` names, `0.75rem` metadata, `0.8125rem` bold price, transparent rows on ink text with Panel hover/focus and a centered Signal Ink "View all results" row; 48–52px rows). The search input is a real ARIA 1.2 combobox (`role="combobox"`, `aria-expanded`, `aria-controls="suggest"`, `aria-autocomplete="list"`, described by the visible-to-AT `#searchHint`); suggestions re-role as `listbox` with `option` rows when open, empty results use `role="status"`, ArrowUp/ArrowDown move through options, and submitting moves focus to the `tabindex="-1"` results heading while a polite `#srStatus` region announces the result count.

**Hero & Price Card** — the signature proof block: Hero Ground 22px-radius split panel with a hairline border; left side carries the narrative, right side a surface bordered stage with the GPU illustration (not a live region; its interactive buttons are never inside `aria-live`). The floating price card is a 12px-radius surface card showing product name, `1.1875rem` EGP price, a green "Available" count, per-warehouse chips below a 1px dashed divider (Cairo-first highlighted in Signal Soft/Ink), and a muted shipping/fulfillment line with a signal truck icon. Each chip renders `Warehouse N/M` plus visually hidden "available"/"reserved" labels (translated in both locales) so the slash-separated counts read unambiguously. Below 600px it becomes a docked card under the art.

**Category Tiles** — 14px-radius surface bordered tiles with a 40px Warm Panel icon square (24px stroke icon in Ink 2), `0.8125rem`/600 name, and a `0.75rem` muted stock line ("24 in stock"; low stock in gold, sold-out in danger). Hover washes the tile ground Signal Wash, tints the border Signal Line and the icon square Signal Soft with a Signal Ink icon, and lifts 1px.

**Product Cards** — 16px-radius surface bordered cards: 124px Warm Well thumb with authored SVG art and optional top-start flag; body padding 12px 14px 14px; `0.75rem` uppercase brandline; `0.8125rem`/600 two-line-clamped title (full-row button with 44px min height for quick view); `0.75rem` stock line with 6px green/gold/crimson dot and bold Available count plus muted fulfilling warehouse ("Ships from Cairo"); bottom row pinned with `1.0625rem`/800 EGP price and signal Add button. Sold-out cards desaturate the art to 45% opacity and mute the price.

**Offers & Gaming Builds** — 16px-radius surface bordered cards. Offers: Signal Soft header with a Signal Line divider, 52px Warm Panel art well, `0.9375rem`/700 title, surface offer tag outlined in Signal Line with Signal Ink text; itemized list with qty, truncated name, price; stock line; surface footer with struck "was", `1.1875rem`/800 "now", green savings. Builds: real table with `0.75rem` uppercase headers, `0.75rem` cells, signal-ink category micro-label above each part name, inline availability dot, end-aligned tabular amounts, and a Panel 2 footer with uppercase total label and `1.125rem`/800 EGP total. At ≤480px rows stack (part full-width, then stock + price) with explicit ARIA table roles so 320px English never clips prices; reduced inline padding applies at ≤600px.

**Brand Tiles** — 14px-radius surface bordered tiles in a 6/4/2 grid, `1rem`/800 brand wordmark with `0.75rem` muted part-count line; hover shifts to Panel 2 with a stronger border.

**Cart Drawer & Modals** — end-aligned 430px slide-over on surface with ink scrim; header `1.125rem`/700 with 44px round close button; line items use 64px Warm Panel thumbs, 44×44 qty steppers (8px radius), 44×44 icon-only remove action, wrapping controls so 320px never overflows, and a Panel 2 sticky footer showing subtotal math, sample note, primary checkout button, secondary "Request B2B quote" button. Modals sit on a blurred scrim in an 18px-radius surface panel (560px, 760px wide variant) with 24px body padding and `.modal-actions` buttons sharing one flexible row (min 150px, wrapping on mobile; long labels wrap inside the button). Quick view uses a 230px Warm Panel art column beside a details column (`1.5625rem`/800 price, full per-warehouse stock table with 5px signal availability bars and a signal-soft "Fulfilling" tag, "Cairo first" ordering) and collapses to one column ≤900px. Inputs: 10px radius, Strong Line border, `0.8125rem` text, surface fill, signal caret and 2px signal focus outline; field errors appear inline in Danger Crimson with `role="alert"`, required fields carry `required`/`aria-required="true"`, invalid fields get `aria-invalid="true"` plus `aria-describedby`/`aria-errormessage` pointing to `#authError`, correction clears the attributes on input, and focus moves to the first invalid field. Focus lifecycle: overlays save the trigger with `canFocus()` checks, cart/overlay close restores the trigger (or `#cartBtn` fallback, or the drawer's close control when a modal closes over the open cart), cart qty/remove re-renders restore the equivalent `data-key`/`data-qty` control, and closing the mobile menu (Escape or navigation) returns focus to `#menuBtn` when focus was inside it.

**State Blocks, Skeletons & Banners** — error state is an inline Danger Soft banner (14px bold title, `0.8125rem` copy, retry button) inside the page while the rest stays legible; empty search and empty rails use a dashed Strong Line box on Panel 2; loading uses skeleton cards and tiles with a 1.4s warm-stone sweep (`--sk-a → --sk-b`: `#efe9df → #fbf9f5` light, `#241f1a → #1a1714` dark), disabled and paused under `prefers-reduced-motion`. Toasts are ink pills with paper text and a `--toast-ok` / `--toast-warn` icon, centered above the bottom edge, with their pop animation removed under reduced motion.

**Sample Markers** — synthetic demonstration data is declared around every figure: the hero price-card subline ("Synthetic demo offer"), the category header note ("Live availability across 4 warehouses · synthetic demo data"), shelf sublines (ranked by synthetic demo order volume; added to the synthetic demo catalogue; part counts in the synthetic demo catalogue), the quick-view "Synthetic demo product" label with its price/stock disclaimer, and the footer disclaimer. Price, stock, and offer figures never appear bare without this synthetic context, and the review-only state bar repeats the disclaimer.

## Do's and Don'ts

### Do:
- **Do** keep the page ground paper `#ffffff` in light and graphite `#131110` in dark; keep the announcement bar, footer, flags, toast, and cart badge on ink/paper inversion.
- **Do** pair every EGP price with real per-warehouse availability (Available vs Reserved), the fulfilling warehouse named, and Cairo-first fulfillment.
- **Do** use signal vermilion (`#bf3f12` / `#ff7a3d`) for every primary action, link-adjacent accent, and focus ring, deepening to `#9a300b` / brightening to `#ff9463` on hover, with `--accent-ink` for accent text on grounds.
- **Do** isolate numbers and EGP amounts LTR with tabular numerals (`direction: ltr; unicode-bidi: isolate; font-variant-numeric: tabular-nums`) in both English and Arabic.
- **Do** switch to Readex Pro and `dir="rtl"` with zero letter-spacing for Arabic, mirroring grids and directional icons.
- **Do** use `--muted` (never lighter) for text below 14px on paper, Warm Panel, and their dark counterparts.
- **Do** honour `prefers-color-scheme` on first run, persist manual choice in `localStorage['heg-theme']`, set `data-theme` before paint, sync `<meta name="theme-color">` to the active bar surface, and keep every translated string (including theme labels, footer "Prototype v1", hero chip labels, and aria) in both `en` and `ar`.
- **Do** keep interactive controls at least 44×44px on mobile (icon buttons, qty/remove steppers, modal/drawer close, add/more buttons, footer links, suggestion rows), restore focus after every overlay/cart/menu interaction, and use the ARIA combobox/listbox pattern for search suggestions.
- **Do** label synthetic demonstration data around every price, stock, and offer figure (hero price-card subline, section notes, quick-view label, footer disclaimer), and route checkout to sign-in and B2B to the approval gate — never a dead button.

### Don't:
- **Don't** add a second accent hue, gradient text, gradient fills on UI surfaces, glassmorphism, or dark "gamer" neon theatrics. Illustration colours inside hardware art are the only exception.
- **Don't** use cool slate / electric blue (`#0f172a`, `#2563eb`, `#f1f5f9`, `#64748b`) as UI chrome — that generic scheme was deliberately retired.
- **Don't** show a decorative "In Stock" badge without warehouse-level counts and the fulfilling warehouse.
- **Don't** put resting shadows on cards or tiles — borders at rest, soft lift on hover and on floating layers only.
- **Don't** use zero-offset colored halos, hard offset shadows, kickers/eyebrows above sections, or side-stripe borders.
- **Don't** render functional text below `0.75rem` (12px), and don't hardcode literal colours (`#fff`, etc.) in component rules — resolve bar/footer text through `--bar-strong` / `--bar-*` tokens and document new prototype tokens here.
- **Don't** fabricate testimonials, review counts, benchmarks, delivery promises, or brand claims; demonstration copy must stay clearly synthetic.
- **Don't** leave Arabic strings in English or English strings in Arabic; every user-facing string lives in both `en` and `ar` dictionaries.
- **Don't** ship dark mode as a CSS `filter: invert()` or a separate layout; it is the same system with swapped tokens.
