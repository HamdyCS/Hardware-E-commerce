const configuredBaseUrl = import.meta.env.VITE_API_URL ?? '/api/v1'

export const API_BASE_URL = configuredBaseUrl.replace(/\/+$/, '') || '/api/v1'

const authBase = `${API_BASE_URL}/auth`

export const authEndpoints = {
  register: `${authBase}/register`,
  verifyRegistration: `${authBase}/register/verify`,
  resendRegistration: `${authBase}/register/resend`,
  signInEmail: `${authBase}/sign-in/email`,
  verifyEmailSignIn: `${authBase}/sign-in/email/verify`,
  forgotPassword: `${authBase}/password/forgot`,
  resetPassword: `${authBase}/password/reset`,
  googleStart: `${authBase}/google/start`,
  refresh: `${authBase}/refresh`,
  signOut: `${authBase}/sign-out`,
  me: `${authBase}/me`,
  checkoutEligibility: `${authBase}/checkout-eligibility`,
} as const

export function buildGoogleStartUrl(returnUrl?: string | null): string {
  const base = authEndpoints.googleStart
  if (!returnUrl) {
    return base
  }

  return `${base}?returnUrl=${encodeURIComponent(returnUrl)}`
}

export const config = {
  apiBaseUrl: API_BASE_URL,
  auth: authEndpoints,
} as const
