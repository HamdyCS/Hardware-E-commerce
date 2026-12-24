import axios, { type AxiosError, type InternalAxiosRequestConfig } from 'axios'
import { authEndpoints } from '@/config'
import { store } from '@/store'
import { signedIn, signedOut } from '@/store/slices/authSlice'
import type { AuthUserEnvelope } from '@/types/auth'
import { toApiError } from './apiError'

type RetryableRequestConfig = InternalAxiosRequestConfig & {
  _retry?: boolean
  skipAuthRefresh?: boolean
}

const rawRefreshClient = axios.create({
  withCredentials: true,
  headers: { 'Content-Type': 'application/json' },
})

export const apiClient = axios.create({
  withCredentials: true,
  headers: { 'Content-Type': 'application/json' },
  timeout: 20_000,
})

let refreshPromise: Promise<AuthUserEnvelope> | null = null

function performRefresh(): Promise<AuthUserEnvelope> {
  if (!refreshPromise) {
    refreshPromise = rawRefreshClient
      .post<AuthUserEnvelope>(authEndpoints.refresh)
      .then((response) => response.data)
      .finally(() => {
        refreshPromise = null
      })
  }

  return refreshPromise
}

function shouldAttemptRefresh(url: string | undefined): boolean {
  if (!url) {
    return false
  }

  const path = url.split('?')[0]
  if (path.endsWith('/auth/me') || path.endsWith('/auth/checkout-eligibility')) {
    return true
  }

  return !path.includes('/auth/')
}

apiClient.interceptors.response.use(
  (response) => response,
  async (error: AxiosError) => {
    const config = error.config as RetryableRequestConfig | undefined
    const status = error.response?.status

    if (
      !config ||
      status !== 401 ||
      config._retry ||
      config.skipAuthRefresh ||
      !shouldAttemptRefresh(config.url)
    ) {
      return Promise.reject(toApiError(error))
    }

    config._retry = true
    const wasAuthenticated = store.getState().auth.status === 'authenticated'

    try {
      const envelope = await performRefresh()
      store.dispatch(signedIn(envelope.user))
      return apiClient(config)
    } catch (refreshError) {
      const normalized = toApiError(refreshError)
      store.dispatch(signedOut({
        notice: wasAuthenticated ? 'session_expired' : null,
      }))

      return Promise.reject(
        normalized.status === 401
          ? normalized
          : toApiError(error),
      )
    }
  },
)
