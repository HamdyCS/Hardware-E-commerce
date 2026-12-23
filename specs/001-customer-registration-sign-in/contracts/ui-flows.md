# Contract: Prototype & Frontend UI Flows

**Feature**: `001-customer-registration-sign-in` | **Date**: 2026-12-23

**Gate**: The standalone prototype at `Frontend/Prototypes/customer-registration-sign-in.html`
(with assets under `Frontend/Prototypes/assets/`) MUST be delivered, reviewed, and explicitly
accepted by the user **before** any production `Frontend/src` or `Backend/` code is written
(Constitution Principle II). After delivery, stop and wait for approval or requested changes.
It must open directly in a browser with no build step.

## Visual system

Use the accepted storefront design system from `Frontend/DESIGN.md` (captured from
`Prototypes/storefront-homepage.html` and its assets): warm paper/graphite/single signal vermilion
light theme, warm graphite "after-hours" dark theme with ember signal, Inter + Readex Pro fonts
(self-hosted files already under `Frontend/Prototypes/assets/fonts/`), radii/spacing/shadow rules,
LTR-isolated tabular numerals, visible light/dark toggle persisted in `localStorage['heg-theme']`
(default OS preference, set before paint), and `prefers-reduced-motion` handling. No cool-slate or
electric-blue palette, no resting card shadows, no fabricated claims. Use clearly labeled synthetic
demo data only. Every functional string exists in both English and Arabic (Egyptian Arabic
register); switching language updates `dir` (`rtl`/`ltr`) and `lang`, mirrors layouts/icons, and
forces zero letter-spacing in Arabic.

## Required prototype screens and states

The prototype must include a review-only control bar to switch: theme (light/dark), locale
(en/ar RTL), viewport (mobile/tablet/desktop, including 320px-width behavior), and flow states.
It must show the real flow (not dead screens):

1. **Register** (`/register`)
   - Fields: full name, email, password (no phone field — explicitly absent, with a short note in
     the flow that a phone can be added later before ordering).
   - States: default; loading/submitting (disabled submit + spinner/skeleton); field validation
     errors shown all at once with inline messages + error summary; `email_in_use` error with
     "Sign in" / "Forgot password" guidance; rate-limited (`429`) with cool-down message; email
     delivery failure (`500`) with retry action; server/network error.
2. **Verify email** (`/verify-email?email=...`)
   - 6-digit numeric code input (`inputMode="numeric"`, `autoComplete="one-time-code"`), LTR-isolated.
   - States: default; verifying/loading; success (signed-in transition); invalid code; expired code;
     locked code with "resend code" guidance; resend loading / rate-limited; email delivery failure
     with retry; ability to change email / go back to register.
3. **Sign in — Step 1** (`/sign-in`)
   - Email + password, "Continue with Google", links to register and forgot password.
   - States: default; loading; invalid credentials (generic message identical for unknown email and
     wrong password); rate-limited with cool-down and generic copy; Google redirecting/loading;
     Google cancelled/denied/failed/unverified-email retryable banners; session-expired notice when
     redirected from a protected route; return-destination context preserved.
   - Google button visually distinct but within the design system; no email code required for
     Google.
4. **Sign in — Step 2: verify code** (`/sign-in/verify?email=...`)
   - 6-digit code input; resend/restart option; back to Step 1.
   - States: default; verifying/loading; invalid/expired/locked code; resend rate-limited; delivery
     failure.
5. **Forgot password** (`/forgot-password`)
   - Email field; submit.
   - States: default; loading; generic success confirmation ("If an account exists...") shown for
     any email; rate-limited; network error. No account-existence disclosure.
6. **Reset password** (`/reset-password?email=...`)
   - Email + 6-digit code + new password + confirm password.
   - States: default; loading; password policy errors; invalid/expired/locked code; success
     confirmation directing to sign in with new password; rate-limited resend.
7. **Signed-in account confirmation** (`/account`, minimal proof screen)
   - Shows the authenticated customer (synthetic demo name/email), "Sign out" action, and session
     info. Used to prove signed-in state, persistence across refresh, and sign-out returning to a
     signed-out state. Profile management itself is Feature 1.2 / out of scope.
   - States: loading session check (skeleton); authenticated default; signed-out (redirect notice).
8. **Protected route / checkout gate** (permission-restricted state)
   - A protected-route demo panel: unauthenticated visitor attempting a protected customer action
     or checkout is blocked and sees the sign-in prompt with intended destination preserved.
   - After authentication: returns to the intended destination (simulated protected/checkout
     landing).
   - Authenticated customer without a phone number attempting checkout sees a phone-required notice
     (no order placed). Include a demo toggle (prototype-only) for "has phone" to show both states.
   - Authenticated-with-phone shows the allowed continuation state.

## Flow transitions (prototype and production)

```text
Register ──202──▶ Verify email ──valid code──▶ Account (signed in)
Register ──409 email_in_use──▶ Sign in / Forgot password
Verify email ──invalid/expired/locked──▶ stay + clear guidance + resend
Sign in Step 1 ──202──▶ Verify sign-in code ──valid code──▶ returnUrl or Account
Sign in Step 1 ──401──▶ generic invalid-credentials error
Sign in Step 1 ──Google──▶ Google consent ──callback──▶ returnUrl or Account / Sign in with authError
Forgot password ──202──▶ generic confirmation
Reset password ──200──▶ Sign in with success notice
Protected route (no session) ──▶ Sign in?returnUrl=... ──success──▶ original destination
Protected route (session, no phone) ──▶ phone-required notice (no order)
Sign out ──▶ signed-out state + sign-in screen
Session expired / refresh failed ──▶ Sign in?returnUrl=... with expired notice
```

Prototype interactions must be functional client-side (hash/section navigation or JS state), not
static images. All error/success/loading states switchable from the review bar.

## Production frontend contract (after prototype acceptance)

| Route | Page component | Guard | Primary API calls |
|---|---|---|---|
| `/register` | `pages/auth/RegisterPage.tsx` | `GuestOnly` | `POST /auth/register` |
| `/verify-email` | `pages/auth/VerifyEmailPage.tsx` | `GuestOnly` | `POST /auth/register/verify`, `POST /auth/register/resend` |
| `/sign-in` | `pages/auth/SignInPage.tsx` | `GuestOnly` | `POST /auth/sign-in/email`, Google start redirect, `GET /auth/me` after callback |
| `/sign-in/verify` | `pages/auth/VerifySignInPage.tsx` | `GuestOnly` | `POST /auth/sign-in/email/verify` |
| `/forgot-password` | `pages/auth/ForgotPasswordPage.tsx` | `GuestOnly` | `POST /auth/password/forgot` |
| `/reset-password` | `pages/auth/ResetPasswordPage.tsx` | `GuestOnly` | `POST /auth/password/reset` |
| `/account` | `pages/auth/AccountPage.tsx` | `RequireCustomer` | `GET /auth/me`, `POST /auth/sign-out` |
| protected/checkout destination | route guard demo/consumer | `RequireCustomer` (+ checkout gate hook) | `GET /auth/checkout-eligibility` |

Session lifecycle in the SPA:
- On app start, TanStack Query calls `GET /auth/me`; `401` triggers one single-flight
  `POST /auth/refresh` (Axios interceptor) and retry. If refresh fails, Redux auth state becomes
  signed-out and protected routes redirect to `/sign-in?returnUrl=...`.
- Auth mutations update the Redux auth slice and invalidate/refetch `me`; no tokens are stored in
  JS-accessible storage.
- `sign-out` calls `POST /auth/sign-out`, clears client auth state/query cache, and redirects to
  `/sign-in`.
- Language switch updates i18next, `<html lang>`/`dir`, and persisted preference; theme switch
  updates `data-theme` and `localStorage['heg-theme']` as in the homepage prototype.
- All API error codes from `contracts/auth-api.md` map to localized messages; unknown codes fall
  back to a generic localized error. Field errors from `errors` map to Formik fields.

## Responsive and locale review matrix (prototype and production)

| Viewport | Width | Requirements |
|---|---|---|
| Mobile | 320–600px | Single column; 44px minimum touch targets; no horizontal overflow in either locale; numeric fields LTR-isolated; code input usable with numeric keyboard |
| Tablet | 601–900px | Centered form card (max width ~440–480px) with comfortable gutters; two-column split only where content allows |
| Desktop | ≥901px | Centered auth panel within the 1440px shell; optional supporting context panel using existing warm-paper/graphite/signal tokens; no generic templated SaaS look |

Each screen must be reviewed in both `en` (`ltr`) and `ar` (`rtl`), light and dark, with loading,
empty/signed-out, error, and permission-restricted states visible in the prototype.
