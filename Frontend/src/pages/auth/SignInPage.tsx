import { useEffect, useState } from 'react'
import { useTranslation } from 'react-i18next'
import { Link, useSearchParams } from 'react-router'
import { useDispatch } from 'react-redux'
import { FiShield } from 'react-icons/fi'
import type { AppDispatch, RootState } from '@/store'
import { useAppSelector } from '@/store/hooks'
import { clearNotice } from '@/store/slices/authSlice'
import type { AuthNotice } from '@/types/auth'
import { AuthLayout } from '@/components/auth/AuthLayout'
import { AuthCard } from '@/components/auth/AuthCard'
import { AuthAlert, AuthAlertIcon } from '@/components/auth/AuthAlert'
import { StepPills } from '@/components/auth/StepPills'
import { SignInEmailForm } from '@/components/auth/SignInEmailForm'
import { GoogleButton } from '@/components/auth/GoogleButton'
import { FormFooter } from '@/components/ui/form'
import { useGoogleSignIn } from '@/hooks/useAuth'
import { sanitizeReturnUrl } from '@/lib/navigation'

type NoticeKind = AuthNotice | 'newCode'

const knownAuthErrors = new Set([
  'google_cancelled',
  'google_denied',
  'google_failed',
  'google_unverified_email',
])

function normalizeAuthError(value: string | null): string | null {
  return value && knownAuthErrors.has(value) ? value : null
}

function normalizeNotice(value: string | null): NoticeKind | null {
  if (
    value === 'session_expired' ||
    value === 'signed_out' ||
    value === 'password_reset' ||
    value === 'newCode'
  ) {
    return value
  }
  return null
}

function NoticeBanner({ notice }: { notice: NoticeKind }) {
  const { t } = useTranslation('auth')

  if (notice === 'session_expired') {
    return (
      <AuthAlert
        variant="info"
        icon={<AuthAlertIcon name="clock" />}
        title={t('si.sessionExpiredTitle')}
        body={t('si.sessionExpiredBody')}
      />
    )
  }

  if (notice === 'signed_out') {
    return (
      <AuthAlert
        variant="info"
        icon={<AuthAlertIcon name="lock" />}
        title={t('si.signedOutTitle')}
        body={t('si.signedOutBody')}
      />
    )
  }

  if (notice === 'password_reset') {
    return (
      <AuthAlert
        variant="success"
        title={t('si.passwordResetTitle')}
        body={t('si.passwordResetBody')}
      />
    )
  }

  return (
    <AuthAlert
      variant="info"
      icon={<AuthAlertIcon name="info" />}
      title={t('si.newCodeTitle')}
      body={t('si.newCodeBody')}
    />
  )
}

export default function SignInPage() {
  const { t } = useTranslation('auth')
  const dispatch = useDispatch<AppDispatch>()
  const [searchParams, setSearchParams] = useSearchParams()
  const noticeFromStore = useAppSelector((state: RootState) => state.auth.notice)
  const [notice] = useState<NoticeKind | null>(
    () => normalizeNotice(searchParams.get('notice')) ?? noticeFromStore,
  )
  const [authError, setAuthError] = useState<string | null>(() =>
    normalizeAuthError(searchParams.get('authError')),
  )

  const returnUrlParam = searchParams.get('returnUrl')
  const safeReturnUrl = returnUrlParam ? sanitizeReturnUrl(returnUrlParam) : null
  const initialEmail = (searchParams.get('email') ?? '').trim().toLowerCase()
  const google = useGoogleSignIn(safeReturnUrl)

  useEffect(() => {
    dispatch(clearNotice())
  }, [dispatch])

  useEffect(() => {
    if (!searchParams.has('authError') && !searchParams.has('notice')) {
      return
    }

    const next = new URLSearchParams(searchParams)
    next.delete('authError')
    next.delete('notice')
    setSearchParams(next, { replace: true })
  }, [searchParams, setSearchParams])

  const registerParams = new URLSearchParams()
  if (initialEmail) {
    registerParams.set('email', initialEmail)
  }
  if (safeReturnUrl) {
    registerParams.set('returnUrl', safeReturnUrl)
  }
  const registerHref = registerParams.toString()
    ? `/register?${registerParams.toString()}`
    : '/register'

  const retryGoogle = () => {
    setAuthError(null)
    google.start()
  }

  const renderAuthError = () => {
    if (!authError) {
      return null
    }

    if (authError === 'google_cancelled') {
      return (
        <AuthAlert
          variant="warn"
          icon={<AuthAlertIcon name="alert" />}
          title={t('si.googleCancelTitle')}
          body={t('si.googleCancelBody')}
          actions={
            <button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={retryGoogle}
              disabled={google.isRedirecting}
            >
              {t('si.retryGoogle')}
            </button>
          }
        />
      )
    }

    if (authError === 'google_denied') {
      return (
        <AuthAlert
          variant="warn"
          icon={<AuthAlertIcon name="alert" />}
          title={t('si.googleDeniedTitle')}
          body={t('si.googleDeniedBody')}
          actions={
            <button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={retryGoogle}
              disabled={google.isRedirecting}
            >
              {t('si.retryGoogle')}
            </button>
          }
        />
      )
    }

    if (authError === 'google_unverified_email') {
      return (
        <AuthAlert
          variant="danger"
          icon={<FiShield className="ic" aria-hidden="true" />}
          title={t('si.googleUnverifiedTitle')}
          body={t('si.googleUnverifiedBody')}
          actions={
            <button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={retryGoogle}
              disabled={google.isRedirecting}
            >
              {t('si.retryGoogle')}
            </button>
          }
        />
      )
    }

    return (
      <AuthAlert
        variant="danger"
        icon={<AuthAlertIcon name="alert" />}
        title={t('si.googleFailedTitle')}
        body={t('si.googleFailedBody')}
        actions={
          <button
            type="button"
            className="btn btn-primary btn-sm"
            onClick={retryGoogle}
            disabled={google.isRedirecting}
          >
            {t('si.retryGoogle')}
          </button>
        }
      />
    )
  }

  return (
    <AuthLayout>
      <AuthCard
        title={t('si.title')}
        lede={t('si.lede')}
        steps={<StepPills active={1} />}
      >
        {notice ? <NoticeBanner notice={notice} /> : null}
        {renderAuthError()}

        <SignInEmailForm initialEmail={initialEmail} returnUrl={safeReturnUrl} />

        <div className="divider">{t('reg.or')}</div>

        <GoogleButton
          onClick={() => {
            setAuthError(null)
            google.start()
          }}
          loading={google.isRedirecting}
        />
        <p className="google-note">{t('si.googleNote')}</p>

        <FormFooter>
          <span>{t('si.noAccount')}</span>
          <Link className="btn-link" to={registerHref}>
            {t('si.create')}
          </Link>
        </FormFooter>
      </AuthCard>
    </AuthLayout>
  )
}
