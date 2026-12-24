export type UserRole = 'Customer' | 'Employee' | 'Admin'

export type AuthMethod = 'email' | 'google'

export interface AuthUser {
  id: string
  fullName: string
  email: string
  role: UserRole | string
  phoneNumber: string | null
  hasPhoneNumber: boolean
  authMethods: AuthMethod[]
  createdAt: string
}

export interface AuthUserEnvelope {
  user: AuthUser
}

export interface RegisterRequest {
  fullName: string
  email: string
  password: string
}

export interface RegisterResponse {
  status: 'verification_sent'
  email: string
  expiresInSeconds: number
}

export interface ResendRegistrationResponse {
  status: 'verification_sent'
  expiresInSeconds: number
}

export interface VerifyEmailRequest {
  email: string
  code: string
}

export interface ResendRequest {
  email: string
}

export interface SignInStep1Request {
  email: string
  password: string
}

export interface SignInStep1Response {
  status: 'token_sent'
  expiresInSeconds: number
}

export interface ForgotPasswordRequest {
  email: string
}

export interface ForgotPasswordResponse {
  status: 'reset_requested'
}

export interface ResetPasswordRequest {
  email: string
  code: string
  newPassword: string
}

export interface ResetPasswordResponse {
  status: 'password_reset'
}

export type CheckoutReason = 'phone_required' | 'account_inactive' | null

export interface CheckoutEligibility {
  canCheckout: boolean
  reason: CheckoutReason
}

export type AuthErrorCode =
  | 'validation_failed'
  | 'invalid_credentials'
  | 'session_invalid'
  | 'unauthenticated'
  | 'email_in_use'
  | 'rate_limited'
  | 'email_delivery_failed'
  | 'code_invalid'
  | 'code_expired'
  | 'code_locked'
  | 'csrf_origin_mismatch'
  | 'forbidden'
  | 'phone_required'
  | 'account_inactive'
  | 'google_failed'
  | 'google_unverified_email'
  | 'network_error'
  | 'unexpected_error'

export type FieldErrors = Record<string, string[]>

export interface ApiProblemDetails {
  type?: string
  title?: string
  status?: number
  detail?: string
  instance?: string
  code?: string
  errors?: FieldErrors
}

export type AuthNotice = 'session_expired' | 'signed_out' | 'password_reset' | null
