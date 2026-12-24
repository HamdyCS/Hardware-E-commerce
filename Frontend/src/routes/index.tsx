import { lazy, Suspense, type ComponentType } from 'react'
import { createBrowserRouter, Navigate } from 'react-router'
import { GuestOnly, RequireCustomer } from './guards'
import { SessionLoadingCard } from '@/components/auth/SessionLoadingCard'

function lazyPage(load: () => Promise<{ default: ComponentType }>) {
  const Page = lazy(load)
  return (
    <Suspense fallback={<SessionLoadingCard />}>
      <Page />
    </Suspense>
  )
}

export const router = createBrowserRouter([
  {
    path: '/',
    element: <Navigate to="/account" replace />,
  },
  {
    element: <GuestOnly />,
    children: [
      {
        path: '/register',
        element: lazyPage(() => import('@/pages/auth/RegisterPage')),
      },
      {
        path: '/verify-email',
        element: lazyPage(() => import('@/pages/auth/VerifyEmailPage')),
      },
      {
        path: '/sign-in',
        element: lazyPage(() => import('@/pages/auth/SignInPage')),
      },
      {
        path: '/sign-in/verify',
        element: lazyPage(() => import('@/pages/auth/VerifySignInPage')),
      },
      {
        path: '/forgot-password',
        element: lazyPage(() => import('@/pages/auth/ForgotPasswordPage')),
      },
      {
        path: '/reset-password',
        element: lazyPage(() => import('@/pages/auth/ResetPasswordPage')),
      },
    ],
  },
  {
    element: <RequireCustomer />,
    children: [
      {
        path: '/account',
        element: lazyPage(() => import('@/pages/auth/AccountPage')),
      },
      {
        path: '/checkout',
        element: lazyPage(() => import('@/pages/checkout/CheckoutGateDemoPage')),
      },
    ],
  },
  {
    path: '*',
    element: <Navigate to="/account" replace />,
  },
])
