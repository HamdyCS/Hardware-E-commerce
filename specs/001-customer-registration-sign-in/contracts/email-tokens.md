# Contract: OTP (Email Action Codes) & Transactional Emails

**Feature**: `001-customer-registration-sign-in` | **Date**: 2026-12-23

This contract covers the 6-digit emailed OTP codes, their Redis cache and email delivery, and the
user-visible email content in English and Arabic. The database representation lives in
`data-model.md` (`Otp` entity with `OtpType` enum). The HTTP interface lives in
`contracts/auth-api.md`.

## OTP rules

| Property | Value |
|---|---|
| Entity / type enum | `Otp` with `Type : OtpType` — `VerifyEmail = 1`, `EmailSignIn = 2`, `ResetPassword = 3` |
| Format | 6 decimal digits, zero-padded (e.g., `042917`); cryptographically random via `RandomNumberGenerator.GetInt32(0, 1_000_000)` |
| Types | `VerifyEmail`, `EmailSignIn`, `ResetPassword` (strictly single-purpose) |
| Expiry | 10 minutes from issuance (configurable default) |
| Attempt limit | 5 failed verification attempts per OTP, then `Locked` (configurable default) |
| Single use | `Used` on successful verification; never valid again |
| Supersession | Issuing a new OTP for the same account + `Type` immediately marks earlier `Pending` OTPs `Superseded` |
| Storage | HMAC-SHA256(`otpType:customerId:code`, server pepper); plaintext code exists only transiently in memory for sending |
| Cache | Redis cache-aside key `cache:otp:{type}:{sha256(email)}` with JSON metadata (`OtpId`, `UserId`, `Type`, `CodeHash`, `ExpiresAt`, `FailedAttempts`, `Status`) and TTL = remaining expiry; never plaintext code; SQL is authoritative; cache miss/Redis error falls back to SQL; invalidated/updated after SQL commit on issue, failed attempt, use, supersede, lock, void, expiry, and reset invalidation |
| Ownership | Bound to the owning account's normalized email; request must supply the same normalized email + `OtpType` |
| Device independence | Valid from any browser/device that supplies the matching email + code (`FR-007`) |
| Delivery failure | Newly issued OTP is voided (`Superseded`); no account activation or session; retryable error (`FR-006`) |
| Rate limit | Max 3 OTP issuances per 15 minutes per normalized email + `OtpType` (`FR-005`, `FR-010`) |

### Per-flow summary

| Flow | `OtpType` | Issued by | Consumed by | On success |
|---|---|---|---|---|
| Registration email verification | `VerifyEmail` | `RegisterCustomer` (new or pending update), `ResendRegistrationVerification` | `VerifyRegistrationEmail` | Account `Active`, session created, cookies set |
| Email sign-in Step 2 | `EmailSignIn` | `SignInEmailStep1` only after valid email + password (`FR-008`) | `VerifyEmailSignInToken` | Session created, cookies set |
| Password recovery | `ResetPassword` | `RequestPasswordReset` only for active email-capable accounts | `ResetPassword` | Password updated, reset OTP used, all other OTPs superseded, all sessions revoked |

## Email content contract

Each transactional email is rendered server-side in the selected locale. The customer-facing
prototype and application must display the same wording keys/content in both `en` and `ar`
(Egyptian Arabic register, per `Frontend/PRODUCT.md`). Both HTML and plain-text variants are sent.
All emails include the code in a large, copyable, LTR-isolated block and state the expiry time in
minutes. Transactional auth emails do not include marketing copy or fabricated claims.

### 1. Registration verification (`OtpType.VerifyEmail`)

- **Subject (en)**: `Your HardwareEG verification code`
- **Subject (ar)**: `كود تأكيد الحساب من HardwareEG`
- **Body facts (both locales)**:
  - greeting with the submitted full name;
  - the 6-digit code (expires in 10 minutes);
  - "If you didn't create an account, you can ignore this email."
  - no phone request, no password, no links containing tokens.

### 2. Email sign-in code (`OtpType.EmailSignIn`)

- **Subject (en)**: `Your HardwareEG sign-in code`
- **Subject (ar)**: `كود تسجيل الدخول من HardwareEG`
- **Body facts**:
  - the 6-digit code (expires in 10 minutes);
  - "We sent this because your email and password were entered on the sign-in page."
  - "If this wasn't you, change your password."
  - no session is active until the code is entered.

### 3. Password reset (`OtpType.ResetPassword`)

- **Subject (en)**: `Reset your HardwareEG password`
- **Subject (ar)**: `إعادة تعيين كلمة المرور لحسابك في HardwareEG`
- **Body facts**:
  - the 6-digit code (expires in 10 minutes);
  - "If you didn't request a password reset, you can ignore this email."
  - resetting the password ends all active sessions.

### 4. Google-only account notice (forgot-password request on a Google-only account)

Sent instead of a reset code to satisfy `FR-017` while the HTTP response remains generic (`FR-018`).

- **Subject (en)**: `Continue signing in with Google`
- **Subject (ar)**: `كمّل تسجيل الدخول باستخدام Google`
- **Body facts**:
  - the account uses Google sign-in and has no email password;
  - use "Continue with Google" on the sign-in page;
  - no reset code is included.

## Delivery behavior

| Situation | Behavior |
|---|---|
| SMTP/provider success | Token remains `Pending`; audit `VerificationCodeIssued`/`SignInTokenIssued`/`PasswordResetRequested` (without code) |
| SMTP/provider failure (registration or resend) | Void token, audit `EmailDeliveryFailed`, return `500 email_delivery_failed`; account remains `PendingVerification`; visitor can retry |
| SMTP/provider failure (sign-in Step 2) | Void token, audit failure, return `500 email_delivery_failed`; customer restarts Step 1 under rate limits |
| SMTP/provider failure (password reset request) | Log/audit failure; return generic `202` (no account enumeration); customer retries request within the rate limit |
| Unknown email on resend / forgot | No email; generic `202` response |

Implementation details:
- `IEmailSender` abstraction in Application (`SendAsync(EmailMessage message, CancellationToken)`).
- `SmtpEmailSender` in Infrastructure using MailKit, configured via `Email:SmtpHost`, `Email:SmtpPort`,
  `Email:UseStartTls`, `Email:Username`, `Email:Password`, `Email:FromAddress`, `Email:FromName`.
- Development/local mode uses a file-backed dev mailbox sender (writes rendered `.eml`/HTML to a
  configurable folder) so no real SMTP credentials are needed.
- Locale selection: request `Accept-Language` (`ar` → Arabic, otherwise English), persisted customer
  preference if present; both templates exist in `Infrastructure/Email/Templates/{en,ar}/`.
- Templates escape the customer's full name. Codes are never logged, included in Problem Details,
  or written to audit records.

## Rate-limit and security logging contract

- Every OTP issuance request passes `IRateLimiter` (key `rl:token:{type}:{sha256(email)}`,
  3 per 15 minutes); blocked requests return `429` with `Retry-After` and do not create OTPs.
- Verification attempts are counted on the OTP row (and mirrored to the Redis OTP cache after SQL
  commit); attempts against an unknown email/type do not reveal whether an account exists
  (generic `code_invalid`). Cache entries never contain plaintext codes; cache failures fall back
  to SQL and never block verification or issuance.
- Logs contain correlation IDs, event type, outcome, account ID when known, and reason code only —
  never the 6-digit code, password, access JWT, or refresh token.
