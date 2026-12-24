import { useMemo, useState, type FormEvent } from 'react'
import { useFormik } from 'formik'
import * as Yup from 'yup'
import { Link, useNavigate } from 'react-router'
import { useTranslation } from 'react-i18next'
import { toast } from 'sonner'
import { FiInfo, FiRefreshCw } from 'react-icons/fi'
import { AuthAlert, AuthAlertIcon } from '@/components/auth/AuthAlert'
import { CodeInput } from '@/components/auth/CodeInput'
import { EmailChip } from '@/components/auth/EmailChip'
import { ErrorSummary } from '@/components/auth/ErrorSummary'
import { Button } from '@/components/ui/button'
import { Form, FormActions, FormFooter } from '@/components/ui/form'
import { useVerifySignIn } from '@/hooks/useAuth'
import { useFocusFirstInvalid } from '@/hooks/useFocusFirstInvalid'
import { toApiError } from '@/lib/apiError'
import { errorCopyKeys } from '@/lib/authErrorCopy'
import { sanitizeReturnUrl } from '@/lib/navigation'

function buildStepOneUrl(
  email: string,
  returnUrl: string | null,
  notice?: string,
): string {
  const params = new URLSearchParams()
  if (email) {
    params.set('email', email)
  }
  if (returnUrl) {
    params.set('returnUrl', sanitizeReturnUrl(returnUrl))
  }
  if (notice) {
    params.set('notice', notice)
  }
  const query = params.toString()
  return query ? `/sign-in?${query}` : '/sign-in'
}

export function VerifySignInForm({
  email,
  returnUrl,
}: {
  email: string
  returnUrl: string | null
}) {
  const { t } = useTranslation('auth')
  const navigate = useNavigate()
  const verifyMutation = useVerifySignIn()
  const [attempt, setAttempt] = useState(0)
  const [errorCode, setErrorCode] = useState<string | null>(null)

  const validationSchema = useMemo(
    () =>
      Yup.object({
        code: Yup.string()
          .required(t('err.codeReq'))
          .matches(/^\d{6}$/, t('err.codeFmt')),
      }),
    [t],
  )

  const formik = useFormik<{ code: string }>({
    initialValues: { code: '' },
    validationSchema,
    onSubmit: async (values) => {
      setErrorCode(null)
      try {
        await verifyMutation.mutateAsync({ email, code: values.code })
        toast.success(t('toast.welcomeBack'))
        navigate(sanitizeReturnUrl(returnUrl, '/account'), { replace: true })
      } catch (error) {
        const apiError = toApiError(error)
        if (
          apiError.code === 'validation_failed' &&
          Object.keys(apiError.errors).length > 0
        ) {
          formik.setErrors({
            code: values.code.length === 0 ? t('err.codeReq') : t('err.codeFmt'),
          })
          return
        }
        setErrorCode(apiError.code)
      }
    },
  })

  useFocusFirstInvalid(attempt, Object.keys(formik.errors).sort().join('|'))

  const isBusy = formik.isSubmitting || verifyMutation.isPending
  const codeError =
    formik.touched.code || attempt > 0 ? formik.errors.code : undefined

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    setAttempt((current) => current + 1)
    formik.handleSubmit(event)
  }

  const restartHref = buildStepOneUrl(email, returnUrl, 'newCode')
  const backHref = buildStepOneUrl(email, returnUrl)

  const renderFeedback = () => {
    if (!errorCode) {
      return null
    }

    if (errorCode === 'code_invalid') {
      return (
        <AuthAlert
          variant="danger"
          title={t('vs.invalidTitle')}
          body={t('vs.invalidBody')}
        />
      )
    }

    if (errorCode === 'code_expired') {
      return (
        <AuthAlert
          variant="danger"
          icon={<AuthAlertIcon name="clock" />}
          title={t('vs.expiredTitle')}
          body={t('vs.expiredBody')}
          actions={
            <Button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={() => navigate(restartHref)}
            >
              {t('vs.restart')}
            </Button>
          }
        />
      )
    }

    if (errorCode === 'code_locked') {
      return (
        <AuthAlert
          variant="danger"
          icon={<AuthAlertIcon name="lock" />}
          title={t('vs.lockedTitle')}
          body={t('vs.lockedBody')}
          actions={
            <Button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={() => navigate(restartHref)}
            >
              {t('vs.restart')}
            </Button>
          }
        />
      )
    }

    if (errorCode === 'rate_limited') {
      return (
        <AuthAlert
          variant="warn"
          icon={<AuthAlertIcon name="clock" />}
          title={t('vs.resendRateTitle')}
          body={t('vs.resendRateBody')}
        />
      )
    }

    if (errorCode === 'email_delivery_failed') {
      return (
        <AuthAlert
          variant="danger"
          title={t('vs.resendDeliveryTitle')}
          body={t('vs.resendDeliveryBody')}
          actions={
            <Button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={() => navigate(restartHref)}
            >
              {t('vs.restart')}
            </Button>
          }
        />
      )
    }

    const keys = errorCopyKeys(errorCode)
    return (
      <AuthAlert
        variant="danger"
        title={t(keys.titleKey, { defaultValue: t('error.unexpected_error.title') })}
        body={t(keys.bodyKey, { defaultValue: t('error.unexpected_error.body') })}
      />
    )
  }

  return (
    <>
      {renderFeedback()}
      {isBusy ? (
        <AuthAlert
          variant="info"
          icon={<AuthAlertIcon name="info" />}
          title={t('vs.submitting')}
          body={t('vs.loadingNote')}
        />
      ) : null}

      <EmailChip label={t('vs.sentTo')} email={email} />

      <ErrorSummary
        items={
          attempt > 0 && formik.errors.code
            ? [{ field: 'code', id: 'vsCode', message: formik.errors.code }]
            : []
        }
      />

      <Form onSubmit={handleSubmit} aria-busy={isBusy}>
        <CodeInput
          id="vsCode"
          name="code"
          value={formik.values.code}
          error={codeError}
          disabled={isBusy}
          metaRight={t('ver.expires')}
          onChange={(value) => void formik.setFieldValue('code', value)}
          onBlur={() => void formik.setFieldTouched('code', true)}
        />

        <div className="auth-note">
          <FiInfo className="ic" aria-hidden="true" />
          <span>{t('vs.resendNote')}</span>
        </div>

        <Button
          className="btn btn-primary btn-block"
          type="submit"
          disabled={isBusy}
          aria-busy={isBusy}
        >
          {isBusy ? (
            <>
              <span className="spinner" aria-hidden="true" />
              <span>{t('vs.submitting')}</span>
            </>
          ) : (
            t('vs.submit')
          )}
        </Button>
      </Form>

      <FormActions style={{ marginTop: 10 }}>
        <Button
          type="button"
          className="btn btn-ghost btn-block"
          onClick={() => navigate(restartHref)}
          disabled={isBusy}
        >
          <FiRefreshCw className="ic" aria-hidden="true" />
          <span>{t('vs.resend')}</span>
        </Button>
      </FormActions>

      <FormFooter>
        <Link className="btn-link" to={backHref}>
          {t('vs.back')}
        </Link>
      </FormFooter>
    </>
  )
}
