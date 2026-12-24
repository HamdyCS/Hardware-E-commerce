import { useSearchParams } from 'react-router'
import { AuthLayout } from '@/components/auth/AuthLayout'
import { ForgotPasswordForm } from '@/components/auth/ForgotPasswordForm'

export default function ForgotPasswordPage() {
  const [searchParams] = useSearchParams()
  const initialEmail = (searchParams.get('email') ?? '').trim().toLowerCase()

  return (
    <AuthLayout>
      <ForgotPasswordForm initialEmail={initialEmail} />
    </AuthLayout>
  )
}
