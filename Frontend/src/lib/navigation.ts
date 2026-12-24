import { hasControlCharacters } from './a11y'

export function sanitizeReturnUrl(value: string | null | undefined, fallback = '/account'): string {
  if (!value) {
    return fallback
  }

  const trimmed = value.trim()
  if (
    !trimmed.startsWith('/') ||
    trimmed.startsWith('//') ||
    trimmed.includes('\\') ||
    hasControlCharacters(trimmed)
  ) {
    return fallback
  }

  return trimmed
}

export function currentPathWithQuery(pathname: string, search: string, hash = ''): string {
  return `${pathname}${search}${hash}`
}

export function buildSignInUrl(options: {
  returnUrl?: string | null
  notice?: 'session_expired' | 'signed_out' | 'password_reset' | null
  email?: string | null
} = {}): string {
  const params = new URLSearchParams()
  if (options.returnUrl) {
    params.set('returnUrl', sanitizeReturnUrl(options.returnUrl, '/account'))
  }
  if (options.notice) {
    params.set('notice', options.notice)
  }
  if (options.email) {
    params.set('email', options.email.trim().toLowerCase())
  }

  const query = params.toString()
  return query ? `/sign-in?${query}` : '/sign-in'
}

export function appendReturnUrl(path: string, returnUrl?: string | null): string {
  if (!returnUrl) {
    return path
  }

  const safe = sanitizeReturnUrl(returnUrl, '/account')
  const separator = path.includes('?') ? '&' : '?'
  return `${path}${separator}returnUrl=${encodeURIComponent(safe)}`
}
