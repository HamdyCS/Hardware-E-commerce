import { apiClient } from '@/lib/apiClient'
import { authEndpoints, buildGoogleStartUrl } from '@/config'
import type {
  AuthUser,
  AuthUserEnvelope,
  CheckoutEligibility,
  ForgotPasswordRequest,
  ForgotPasswordResponse,
  RegisterRequest,
  RegisterResponse,
  ResendRegistrationResponse,
  ResetPasswordRequest,
  ResetPasswordResponse,
  SignInStep1Request,
  SignInStep1Response,
  VerifyEmailRequest,
} from '@/types/auth'

export const authService = {
  async register(payload: RegisterRequest): Promise<RegisterResponse> {
    const response = await apiClient.post<RegisterResponse>(
      authEndpoints.register,
      payload,
    )
    return response.data
  },

  async verifyRegistrationEmail(payload: VerifyEmailRequest): Promise<AuthUserEnvelope> {
    const response = await apiClient.post<AuthUserEnvelope>(
      authEndpoints.verifyRegistration,
      payload,
    )
    return response.data
  },

  async resendRegistrationVerification(email: string): Promise<ResendRegistrationResponse> {
    const response = await apiClient.post<ResendRegistrationResponse>(
      authEndpoints.resendRegistration,
      { email },
    )
    return response.data
  },

  async signInEmailStep1(payload: SignInStep1Request): Promise<SignInStep1Response> {
    const response = await apiClient.post<SignInStep1Response>(
      authEndpoints.signInEmail,
      payload,
    )
    return response.data
  },

  async verifyEmailSignInCode(payload: VerifyEmailRequest): Promise<AuthUserEnvelope> {
    const response = await apiClient.post<AuthUserEnvelope>(
      authEndpoints.verifyEmailSignIn,
      payload,
    )
    return response.data
  },

  async requestPasswordReset(payload: ForgotPasswordRequest): Promise<ForgotPasswordResponse> {
    const response = await apiClient.post<ForgotPasswordResponse>(
      authEndpoints.forgotPassword,
      payload,
    )
    return response.data
  },

  async resetPassword(payload: ResetPasswordRequest): Promise<ResetPasswordResponse> {
    const response = await apiClient.post<ResetPasswordResponse>(
      authEndpoints.resetPassword,
      payload,
    )
    return response.data
  },

  async getCurrentUser(): Promise<AuthUser> {
    const response = await apiClient.get<AuthUser>(authEndpoints.me)
    return response.data
  },

  async getCheckoutEligibility(): Promise<CheckoutEligibility> {
    const response = await apiClient.get<CheckoutEligibility>(
      authEndpoints.checkoutEligibility,
    )
    return response.data
  },

  async refresh(): Promise<AuthUserEnvelope> {
    const response = await apiClient.post<AuthUserEnvelope>(authEndpoints.refresh)
    return response.data
  },

  async signOut(): Promise<void> {
    await apiClient.post<void>(authEndpoints.signOut)
  },
}

export function startGoogleSignIn(returnUrl?: string | null): void {
  window.location.assign(buildGoogleStartUrl(returnUrl))
}

export function buildVerifyEmailUrl(
  email: string,
  returnUrl?: string | null,
): string {
  const params = new URLSearchParams()
  params.set('email', email.trim().toLowerCase())
  if (returnUrl) {
    params.set('returnUrl', returnUrl)
  }
  return `/verify-email?${params.toString()}`
}
