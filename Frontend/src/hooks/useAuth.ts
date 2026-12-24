import { useEffect, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import type { AuthUser } from '@/types/auth'
import { authService, startGoogleSignIn } from '@/services/authService'
import { authQueryKeys } from '@/lib/queryClient'
import { useAppDispatch, useAppSelector } from '@/store/hooks'
import { signedIn, signedOut } from '@/store/slices/authSlice'

function useCacheSession() {
  const dispatch = useAppDispatch()
  const queryClient = useQueryClient()

  return (user: AuthUser) => {
    dispatch(signedIn(user))
    queryClient.setQueryData(authQueryKeys.me, user)
    queryClient.removeQueries({ queryKey: authQueryKeys.checkoutEligibility })
  }
}

export function useSessionBootstrap() {
  const dispatch = useAppDispatch()
  const status = useAppSelector((state) => state.auth.status)

  const query = useQuery({
    queryKey: authQueryKeys.me,
    queryFn: authService.getCurrentUser,
    enabled: status === 'loading',
    retry: false,
    staleTime: 60_000,
  })

  useEffect(() => {
    if (status !== 'loading') {
      return
    }

    if (query.isSuccess && query.data) {
      dispatch(signedIn(query.data))
    } else if (query.isError) {
      dispatch(signedOut())
    }
  }, [dispatch, query.data, query.isError, query.isSuccess, status])

  return query
}

export function useCurrentUser() {
  const user = useAppSelector((state) => state.auth.user)
  const status = useAppSelector((state) => state.auth.status)

  return {
    user,
    status,
    isLoading: status === 'loading',
    isAuthenticated: status === 'authenticated' && user !== null,
  }
}

export function useRegister() {
  return useMutation({
    mutationFn: authService.register,
  })
}

export function useVerifyRegistration() {
  const cacheSession = useCacheSession()
  return useMutation({
    mutationFn: authService.verifyRegistrationEmail,
    onSuccess: (data) => {
      cacheSession(data.user)
    },
  })
}

export function useResendRegistration() {
  return useMutation({
    mutationFn: authService.resendRegistrationVerification,
  })
}

export function useSignInEmail() {
  return useMutation({
    mutationFn: authService.signInEmailStep1,
  })
}

export function useVerifySignIn() {
  const cacheSession = useCacheSession()
  return useMutation({
    mutationFn: authService.verifyEmailSignInCode,
    onSuccess: (data) => {
      cacheSession(data.user)
    },
  })
}

export function useForgotPassword() {
  return useMutation({
    mutationFn: authService.requestPasswordReset,
  })
}

export function useResetPassword() {
  return useMutation({
    mutationFn: authService.resetPassword,
  })
}

export function useSignOut() {
  const dispatch = useAppDispatch()
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: authService.signOut,
    onSettled: () => {
      dispatch(signedOut({ notice: 'signed_out' }))
      queryClient.clear()
    },
  })
}

export function useGoogleSignIn(returnUrl?: string | null) {
  const [isRedirecting, setIsRedirecting] = useState(false)

  const start = () => {
    setIsRedirecting(true)
    startGoogleSignIn(returnUrl)
  }

  return { start, isRedirecting }
}
