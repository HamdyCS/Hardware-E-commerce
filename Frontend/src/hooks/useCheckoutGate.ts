import { useEffect } from 'react'
import { useQuery } from '@tanstack/react-query'
import { useLocation, useNavigate } from 'react-router'
import { authQueryKeys } from '@/lib/queryClient'
import { toApiError } from '@/lib/apiError'
import { buildSignInUrl } from '@/lib/navigation'
import { authService } from '@/services/authService'
import { useAppSelector } from '@/store/hooks'

export function useCheckoutGate() {
  const navigate = useNavigate()
  const location = useLocation()
  const user = useAppSelector((state) => state.auth.user)
  const status = useAppSelector((state) => state.auth.status)
  const sessionNotice = useAppSelector((state) => state.auth.notice)
  const isAuthenticated = status === 'authenticated' && user !== null

  const query = useQuery({
    queryKey: authQueryKeys.checkoutEligibility,
    queryFn: authService.getCheckoutEligibility,
    enabled: isAuthenticated,
    retry: false,
  })

  useEffect(() => {
    if (!query.error) {
      return
    }

    const apiError = toApiError(query.error)
    if (
      apiError.status !== 401 &&
      apiError.code !== 'session_invalid' &&
      apiError.code !== 'unauthenticated'
    ) {
      return
    }

    const returnUrl = `${location.pathname}${location.search}${location.hash}`
    navigate(
      buildSignInUrl({
        returnUrl,
        notice: sessionNotice === 'session_expired' ? 'session_expired' : undefined,
      }),
      { replace: true },
    )
  }, [
    location.hash,
    location.pathname,
    location.search,
    navigate,
    query.error,
    sessionNotice,
  ])

  return {
    user,
    status,
    isAuthenticated,
    isLoading: status === 'loading' || (isAuthenticated && query.isLoading),
    isFetching: query.isFetching,
    isError: query.isError,
    error: query.error,
    canCheckout: query.data?.canCheckout ?? false,
    reason: query.data?.reason ?? null,
    refetch: query.refetch,
  }
}
