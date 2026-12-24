import { useAppSelector } from '@/store/hooks'

export function useRequireAuth() {
  const user = useAppSelector((state) => state.auth.user)
  const status = useAppSelector((state) => state.auth.status)
  const notice = useAppSelector((state) => state.auth.notice)

  return {
    user,
    status,
    notice,
    isLoading: status === 'loading',
    isAuthenticated: status === 'authenticated' && user !== null,
  }
}
