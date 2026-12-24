import axios from 'axios'
import type { ApiProblemDetails, FieldErrors } from '@/types/auth'

export class ApiError extends Error {
  status: number
  code: string
  errors: FieldErrors
  retryAfterSeconds?: number
  detail?: string
  problem?: ApiProblemDetails

  constructor(options: {
    message: string
    status: number
    code: string
    errors?: FieldErrors
    retryAfterSeconds?: number
    detail?: string
    problem?: ApiProblemDetails
  }) {
    super(options.message)
    this.name = 'ApiError'
    this.status = options.status
    this.code = options.code
    this.errors = options.errors ?? {}
    this.retryAfterSeconds = options.retryAfterSeconds
    this.detail = options.detail
    this.problem = options.problem
  }
}

const fallbackCodeByStatus: Record<number, string> = {
  400: 'validation_failed',
  401: 'unauthenticated',
  403: 'forbidden',
  404: 'unexpected_error',
  409: 'email_in_use',
  429: 'rate_limited',
  500: 'unexpected_error',
}

function parseRetryAfter(headerValue: unknown): number | undefined {
  if (typeof headerValue === 'string' && /^\d+$/.test(headerValue.trim())) {
    const parsed = Number(headerValue)
    return parsed > 0 ? parsed : undefined
  }

  return undefined
}

export function toApiError(error: unknown): ApiError {
  if (error instanceof ApiError) {
    return error
  }

  if (axios.isAxiosError(error)) {
    const response = error.response
    if (!response) {
      return new ApiError({
        message: error.message || 'Network error',
        status: 0,
        code: 'network_error',
      })
    }

    const data = (response.data ?? {}) as Partial<ApiProblemDetails>
    const status = response.status
    const code = typeof data.code === 'string' && data.code.length > 0
      ? data.code
      : fallbackCodeByStatus[status] ?? 'unexpected_error'
    const errors = data.errors && typeof data.errors === 'object' ? data.errors : {}
    const retryAfter = parseRetryAfter(response.headers['retry-after'])

    return new ApiError({
      message: data.detail || data.title || error.message || 'Request failed',
      status,
      code,
      errors,
      retryAfterSeconds: retryAfter,
      detail: data.detail,
      problem: data as ApiProblemDetails,
    })
  }

  if (error instanceof Error) {
    return new ApiError({
      message: error.message,
      status: 0,
      code: 'unexpected_error',
    })
  }

  return new ApiError({
    message: 'Unexpected error',
    status: 0,
    code: 'unexpected_error',
  })
}

export function retryMinutes(error: ApiError, fallback = 15): number {
  if (!error.retryAfterSeconds) {
    return fallback
  }

  return Math.max(1, Math.ceil(error.retryAfterSeconds / 60))
}
