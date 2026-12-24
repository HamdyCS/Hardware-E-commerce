import { useTranslation } from 'react-i18next'
import { useNavigate, useSearchParams } from 'react-router'
import { FiMail } from 'react-icons/fi'
import { AuthLayout } from '@/components/auth/AuthLayout'
import { AuthCard } from '@/components/auth/AuthCard'
import { StepPills } from '@/components/auth/StepPills'
import { VerifySignInForm } from '@/components/auth/VerifySignInForm'
import { ResultPanel } from '@/components/auth/ResultPanel'
import { Button } from '@/components/ui/button'
import { buildSignInUrl, sanitizeReturnUrl } from '@/lib/navigation'

export default function VerifySignInPage() {
  const { t } = useTranslation('auth')
  const navigate = useNavigate()
  const [searchParams] = useSearchParams()
  const email = (searchParams.get('email') ?? '').trim().toLowerCase()
  const returnUrlParam = searchParams.get('returnUrl')
  const returnUrl = returnUrlParam ? sanitizeReturnUrl(returnUrlParam) : null

  if (!email) {
    return (
      <AuthLayout>
        <ResultPanel
          icon={<FiMail />}
          title={t('vs.missingEmailTitle')}
          body={t('vs.missingEmailBody')}
        >
          <div className="gate-actions">
            <Button
              type="button"
              className="btn btn-primary btn-block"
              onClick={() => navigate(buildSignInUrl({ returnUrl }))}
            >
              {t('vs.missingEmailCta')}
            </Button>
          </div>
        </ResultPanel>
      </AuthLayout>
    )
  }

  return (
    <AuthLayout>
      <AuthCard
        title={t('vs.title')}
        lede={t('vs.lede')}
        steps={<StepPills active={2} />}
      >
        <VerifySignInForm email={email} returnUrl={returnUrl} />
      </AuthCard>
    </AuthLayout>
  )
}
