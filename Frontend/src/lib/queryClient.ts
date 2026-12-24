import { QueryClient } from '@tanstack/react-query'
import { ApiError } from './apiError'

export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 30_000,
      refetchOnWindowFocus: false,
      retry: (failureCount, error) => {
        if (error instanceof ApiError && error.status >= 400 && error.status < 500) {
          return false
        }

        return failureCount < 1
      },
    },
    mutations: {
      retry: false,
    },
  },
})

export const authQueryKeys = {
  me: ['auth', 'me'] as const,
  checkoutEligibility: ['auth', 'checkout-eligibility'] as const,
}
