import { useNavigate } from 'react-router'
import { useTranslation } from 'react-i18next'
import { toast } from 'sonner'
import {
  FiAlertTriangle,
  FiCheckCircle,
  FiClock,
  FiLock,
  FiPhone,
  FiRefreshCw,
  FiShoppingCart,
} from 'react-icons/fi'
import { AuthLayout } from '@/components/auth/AuthLayout'
import { AuthCard } from '@/components/auth/AuthCard'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { useCheckoutGate } from '@/hooks/useCheckoutGate'
import { appendReturnUrl, buildSignInUrl } from '@/lib/navigation'

function CartPreview() {
  const { t } = useTranslation('auth')

  return (
    <div className="cart-mini">
      <div className="cart-mini-head">
        <span>{t('ck.cartTitle')}</span>
        <span className="demo-tag">{t('ck.previewTag')}</span>
      </div>
      <div className="cart-line">
        <div className="cl-name">
          <b>{t('ck.item1')}</b>
          <span>{t('ck.item1Meta')}</span>
        </div>
        <span className="cl-price num">{t('ck.item1Price')}</span>
      </div>
      <div className="cart-line">
        <div className="cl-name">
          <b>{t('ck.item2')}</b>
          <span>{t('ck.item2Meta')}</span>
        </div>
        <span className="cl-price num">{t('ck.item2Price')}</span>
      </div>
      <div className="cart-total">
        <span>{t('ck.total')}</span>
        <span className="num">{t('ck.totalVal')}</span>
      </div>
    </div>
  )
}

export default function CheckoutGateDemoPage() {
  const { t } = useTranslation('auth')
  const navigate = useNavigate()
  const {
    user,
    isAuthenticated,
    isLoading,
    isFetching,
    isError,
    canCheckout,
    reason,
    refetch,
  } = useCheckoutGate()

  const signInHref = buildSignInUrl({ returnUrl: '/checkout' })
  const registerHref = appendReturnUrl('/register', '/checkout')

  const checking = (isLoading && isAuthenticated) || (isFetching && !isError && !canCheckout && reason === null)

  const phoneStatus = user?.hasPhoneNumber
    ? t('ck.phoneStatusYes')
    : t('ck.phoneStatusNo')
  const sessionStatus = isAuthenticated
    ? user?.email
      ? `${t('ck.sessionActive')} — ${user.email}`
      : t('ck.sessionActive')
    : t('ck.sessionNone')

  return (
    <AuthLayout>
      <AuthCard title={t('ck.title')} lede={t('ck.lede')}>
        <CartPreview />

        {!isAuthenticated ? (
          <>
            <div className="gate-icon">
              <FiLock className="ic" aria-hidden="true" />
            </div>
            <h2 className="gate-title">{t('ck.blockedTitle')}</h2>
            <p className="gate-body">{t('ck.blockedBody')}</p>
            <div className="gate-actions">
              <Button
                type="button"
                className="btn btn-primary btn-block"
                onClick={() => navigate(signInHref)}
              >
                {t('ck.blockedSignin')}
              </Button>
              <Button
                type="button"
                className="btn btn-ghost btn-block"
                onClick={() => navigate(registerHref)}
              >
                {t('ck.blockedRegister')}
              </Button>
            </div>
          </>
        ) : isError ? (
          <>
            <div className="gate-icon warn">
              <FiAlertTriangle className="ic" aria-hidden="true" />
            </div>
            <h2 className="gate-title">{t('ck.errorTitle')}</h2>
            <p className="gate-body">{t('ck.errorBody')}</p>
            <div className="gate-actions">
              <Button
                type="button"
                className="btn btn-primary btn-block"
                onClick={() => void refetch()}
                disabled={isFetching}
              >
                {isFetching ? (
                  <>
                    <span className="spinner" aria-hidden="true" />
                    <span>{t('ck.retrying')}</span>
                  </>
                ) : (
                  <>
                    <FiRefreshCw className="ic" aria-hidden="true" />
                    <span>{t('ck.retry')}</span>
                  </>
                )}
              </Button>
            </div>
          </>
        ) : isLoading || checking ? (
          <>
            <div className="gate-icon">
              <FiClock className="ic" aria-hidden="true" />
            </div>
            <h2 className="gate-title">{t('ck.checkingTitle')}</h2>
            <p className="gate-body">{t('ck.checkingBody')}</p>
            <div
              className="skeleton"
              style={{ width: '100%', maxWidth: 320 }}
              aria-hidden="true"
            >
              <Skeleton className="w75" />
              <Skeleton className="w60" />
              <Skeleton className="w40" />
            </div>
            <span className="sr-only" role="status">
              {t('ck.checkingTitle')}
            </span>
          </>
        ) : reason === 'phone_required' ? (
          <>
            <div className="gate-icon warn">
              <FiPhone className="ic" aria-hidden="true" />
            </div>
            <h2 className="gate-title">{t('ck.phoneTitle')}</h2>
            <p className="gate-body">{t('ck.phoneBody')}</p>
            <div className="gate-actions">
              <Button
                type="button"
                className="btn btn-primary btn-block"
                onClick={() => navigate('/account')}
              >
                {t('ck.goAccount')}
              </Button>
            </div>
            <div className="auth-note" style={{ marginTop: 14 }}>
              <FiPhone className="ic" aria-hidden="true" />
              <span>{t('ck.phoneNote')}</span>
            </div>
          </>
        ) : reason === 'account_inactive' || !canCheckout ? (
          <>
            <div className="gate-icon warn">
              <FiAlertTriangle className="ic" aria-hidden="true" />
            </div>
            <h2 className="gate-title">{t('ck.inactiveTitle')}</h2>
            <p className="gate-body">{t('ck.inactiveBody')}</p>
            <div className="gate-actions">
              <Button
                type="button"
                className="btn btn-primary btn-block"
                onClick={() => navigate('/account')}
              >
                {t('ck.goAccount')}
              </Button>
            </div>
          </>
        ) : (
          <>
            <div className="gate-icon ok">
              <FiCheckCircle className="ic" aria-hidden="true" />
            </div>
            <h2 className="gate-title">{t('ck.allowedTitle')}</h2>
            <p className="gate-body">{t('ck.allowedBody')}</p>
            <div className="gate-actions">
              <Button
                type="button"
                className="btn btn-primary btn-block"
                onClick={() => toast.info(t('ck.allowedToast'))}
              >
                <FiShoppingCart className="ic" aria-hidden="true" />
                <span>{t('ck.allowedContinue')}</span>
              </Button>
            </div>
          </>
        )}

        <dl className="meta-list" style={{ marginTop: 18, marginBottom: 0 }}>
          <div className="meta-row">
            <dt>{t('ck.sessionLabel')}</dt>
            <dd className="num" dir={isAuthenticated ? 'ltr' : undefined}>
              {sessionStatus}
            </dd>
          </div>
          <div className="meta-row">
            <dt>{t('ck.phonePresentLabel')}</dt>
            <dd>{phoneStatus}</dd>
          </div>
        </dl>

        {canCheckout && isAuthenticated ? (
          <div className="auth-note" style={{ marginTop: 14 }}>
            <FiCheckCircle className="ic" aria-hidden="true" />
            <span>{t('ck.allowedNote')}</span>
          </div>
        ) : null}
      </AuthCard>
    </AuthLayout>
  )
}
