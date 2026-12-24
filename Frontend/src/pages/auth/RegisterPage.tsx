import { useTranslation } from 'react-i18next'
import { useSearchParams } from 'react-router'
import { AuthLayout } from '@/components/auth/AuthLayout'
import { AuthCard } from '@/components/auth/AuthCard'
import { RegisterForm } from '@/components/auth/RegisterForm'
import { sanitizeReturnUrl } from '@/lib/navigation'

export default function RegisterPage() {
  const { t } = useTranslation('auth')
  const [searchParams] = useSearchParams()
  const returnUrlParam = searchParams.get('returnUrl')
  const returnUrl = returnUrlParam ? sanitizeReturnUrl(returnUrlParam) : null
  const initialEmail = searchParams.get('email') ?? ''

  return (
    <AuthLayout>
      <AuthCard title={t('reg.title')} lede={t('reg.lede')}>
        <RegisterForm returnUrl={returnUrl} initialEmail={initialEmail} />
      </AuthCard>
    </AuthLayout>
  )
}
