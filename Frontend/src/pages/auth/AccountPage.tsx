import { useState } from 'react'
import { useNavigate } from 'react-router'
import { useTranslation } from 'react-i18next'
import { toast } from 'sonner'
import {
  FiCheck,
  FiInfo,
  FiLogOut,
  FiUser,
} from 'react-icons/fi'
import { AuthLayout } from '@/components/auth/AuthLayout'
import { AuthCard } from '@/components/auth/AuthCard'
import { Button } from '@/components/ui/button'
import { useRequireAuth } from '@/hooks/useRequireAuth'
import { useSignOut } from '@/hooks/useAuth'
import { buildSignInUrl } from '@/lib/navigation'
import type { AuthMethod } from '@/types/auth'

function initialsOf(fullName: string): string {
  const parts = fullName.trim().split(/\s+/).filter(Boolean)
  if (parts.length === 0) {
    return 'HE'
  }
  return parts
    .slice(0, 2)
    .map((part) => part.charAt(0).toUpperCase())
    .join('')
}

function methodLabel(method: AuthMethod | string, t: (key: string) => string): string {
  if (method === 'google') {
    return t('ac.methodGoogle')
  }
  if (method === 'email') {
    return t('ac.methodEmail')
  }
  return String(method)
}

function formatCreatedAt(value: string, language: string): string {
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) {
    return value
  }
  try {
    return new Intl.DateTimeFormat(language === 'ar' ? 'ar-EG' : 'en-EG', {
      dateStyle: 'medium',
    }).format(date)
  } catch {
    return date.toISOString().slice(0, 10)
  }
}

export default function AccountPage() {
  const { t, i18n } = useTranslation('auth')
  const navigate = useNavigate()
  const { user } = useRequireAuth()
  const signOutMutation = useSignOut()
  const [signingOut, setSigningOut] = useState(false)

  if (!user) {
    return null
  }

  const busy = signingOut || signOutMutation.isPending
  const fullName = user.fullName || user.email
  const methods = (user.authMethods.length > 0 ? user.authMethods : ['email']).map(
    (method) => methodLabel(method, t),
  )
  const roleLabel = user.role === 'Customer' ? t('ac.roleValue') : user.role
  const createdAt = formatCreatedAt(user.createdAt, i18n.resolvedLanguage ?? i18n.language)

  const handleSignOut = async () => {
    if (busy) {
      return
    }
    setSigningOut(true)
    try {
      await signOutMutation.mutateAsync()
    } catch {
      // Local session state is cleared even if the network request fails.
    } finally {
      setSigningOut(false)
      toast.success(t('ac.signedOutToast'))
      navigate(buildSignInUrl({ notice: 'signed_out' }), { replace: true })
    }
  }

  return (
    <AuthLayout>
      <AuthCard title={t('ac.title')} lede={t('ac.lede')}>
        <div className="account-head">
          <div className="avatar" aria-hidden="true">
            {initialsOf(fullName)}
          </div>
          <div className="account-head-info">
            <b>{fullName}</b>
            <span className="acc-email num" dir="ltr">
              {user.email}
            </span>
            <div className="pill-row">
              <span className="pill">
                <FiUser className="ic" aria-hidden="true" />
                {t('ac.customer')}
              </span>
              <span className="pill ok">
                <FiCheck className="ic" aria-hidden="true" />
                {t('ac.verified')}
              </span>
            </div>
          </div>
        </div>

        <dl className="meta-list">
          <div className="meta-row">
            <dt>{t('ac.fullName')}</dt>
            <dd>{fullName}</dd>
          </div>
          <div className="meta-row">
            <dt>{t('ac.email')}</dt>
            <dd className="num" dir="ltr">
              {user.email}
            </dd>
          </div>
          <div className="meta-row">
            <dt>{t('ac.role')}</dt>
            <dd>{roleLabel}</dd>
          </div>
          <div className="meta-row">
            <dt>{t('ac.methods')}</dt>
            <dd>{methods.join(t('ac.methodSep'))}</dd>
          </div>
          <div className="meta-row">
            <dt>{t('ac.phone')}</dt>
            <dd>
              {user.hasPhoneNumber
                ? user.phoneNumber ?? t('ac.phoneAdded')
                : t('ac.phoneMissing')}
            </dd>
          </div>
          <div className="meta-row">
            <dt>{t('ac.created')}</dt>
            <dd>{createdAt}</dd>
          </div>
        </dl>

        <h2 className="account-section-title">{t('ac.session')}</h2>
        <dl className="meta-list">
          <div className="meta-row">
            <dt>{t('ac.access')}</dt>
            <dd>
              {t('ac.accessVal')}
              <span className="sub">{t('ac.accessSub')}</span>
            </dd>
          </div>
          <div className="meta-row">
            <dt>{t('ac.refresh')}</dt>
            <dd>
              {t('ac.refreshVal')}
              <span className="sub">{t('ac.refreshSub')}</span>
            </dd>
          </div>
          <div className="meta-row">
            <dt>{t('ac.cookie')}</dt>
            <dd>
              {t('ac.cookieVal')}
              <span className="sub">{t('ac.cookieSub')}</span>
            </dd>
          </div>
        </dl>

        <div className="auth-note">
          <FiInfo className="ic" aria-hidden="true" />
          <span>{t('ac.phoneNote')}</span>
        </div>

        <div className="actions-row" style={{ marginTop: 16 }}>
          <Button
            type="button"
            className="btn btn-ghost btn-block"
            onClick={() => void handleSignOut()}
            disabled={busy}
            aria-busy={busy}
          >
            {busy ? (
              <>
                <span className="spinner" aria-hidden="true" />
                <span>{t('ac.signingOut')}</span>
              </>
            ) : (
              <>
                <FiLogOut className="ic" aria-hidden="true" />
                <span>{t('ac.signout')}</span>
              </>
            )}
          </Button>
        </div>
      </AuthCard>
    </AuthLayout>
  )
}
