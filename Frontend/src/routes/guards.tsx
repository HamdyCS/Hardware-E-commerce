import { Navigate, Outlet, useLocation, useSearchParams } from 'react-router'
import { SessionLoadingCard } from '@/components/auth/SessionLoadingCard'
import { useAppSelector } from '@/store/hooks'
import {
  buildSignInUrl,
  currentPathWithQuery,
  sanitizeReturnUrl,
} from '@/lib/navigation'

export function GuestOnly() {
  const status = useAppSelector((state) => state.auth.status)
  const [searchParams] = useSearchParams()

  if (status === 'loading') {
    return <SessionLoadingCard />
  }

  if (status === 'authenticated') {
    const destination = sanitizeReturnUrl(searchParams.get('returnUrl'), '/account')
    return <Navigate to={destination} replace />
  }

  return <Outlet />
}

export function RequireCustomer() {
  const status = useAppSelector((state) => state.auth.status)
  const notice = useAppSelector((state) => state.auth.notice)
  const location = useLocation()

  if (status === 'loading') {
    return <SessionLoadingCard />
  }

  if (status !== 'authenticated') {
    if (notice === 'signed_out') {
      return <Navigate to={buildSignInUrl({ notice: 'signed_out' })} replace />
    }

    const destination = currentPathWithQuery(
      location.pathname,
      location.search,
      location.hash,
    )
    return (
      <Navigate
        to={buildSignInUrl({
          returnUrl: destination,
          notice: notice === 'session_expired' ? 'session_expired' : undefined,
        })}
        replace
      />
    )
  }

  return <Outlet />
}
