import { useSearchParams } from 'react-router'
import { AuthLayout } from '@/components/auth/AuthLayout'
import { ResetPasswordForm } from '@/components/auth/ResetPasswordForm'

export default function ResetPasswordPage() {
  const [searchParams] = useSearchParams()
  const initialEmail = (searchParams.get('email') ?? '').trim().toLowerCase()

  return (
    <AuthLayout>
      <ResetPasswordForm initialEmail={initialEmail} />
    </AuthLayout>
  )
}
