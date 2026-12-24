import { useMemo, useState, type FormEvent } from 'react'
import { useFormik } from 'formik'
import * as Yup from 'yup'
import { Link, useNavigate } from 'react-router'
import { useTranslation } from 'react-i18next'
import { toast } from 'sonner'
import { FiRefreshCw, FiShield } from 'react-icons/fi'
import { AuthAlert, AuthAlertIcon } from '@/components/auth/AuthAlert'
import { CodeInput } from '@/components/auth/CodeInput'
import { EmailChip } from '@/components/auth/EmailChip'
import { ErrorSummary } from '@/components/auth/ErrorSummary'
import { Button } from '@/components/ui/button'
import { Form, FormActions, FormFooter } from '@/components/ui/form'
import { useResendRegistration, useVerifyRegistration } from '@/hooks/useAuth'
import { useFocusFirstInvalid } from '@/hooks/useFocusFirstInvalid'
import { toApiError, retryMinutes } from '@/lib/apiError'
import { errorCopyKeys } from '@/lib/authErrorCopy'
import { appendReturnUrl, sanitizeReturnUrl } from '@/lib/navigation'

interface Feedback {
  code: string
  minutes?: number
  source: 'verify' | 'resend'
}

export function VerifyEmailForm({
  email,
  returnUrl,
}: {
  email: string
  returnUrl: string | null
}) {
  const { t } = useTranslation('auth')
  const navigate = useNavigate()
  const verifyMutation = useVerifyRegistration()
  const resendMutation = useResendRegistration()
  const [attempt, setAttempt] = useState(0)
  const [feedback, setFeedback] = useState<Feedback | null>(null)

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
      setFeedback(null)
      try {
        await verifyMutation.mutateAsync({ email, code: values.code })
        toast.success(t('ver.successToast'))
        navigate(sanitizeReturnUrl(returnUrl, '/account'), { replace: true })
      } catch (error) {
        const apiError = toApiError(error)
        if (
          apiError.code === 'validation_failed' &&
          Object.keys(apiError.errors).length > 0
        ) {
          const value = values.code
          formik.setErrors({
            code: value.length === 0 ? t('err.codeReq') : t('err.codeFmt'),
          })
          return
        }
        setFeedback({
          code: apiError.code,
          minutes: retryMinutes(apiError),
          source: 'verify',
        })
      }
    },
  })

  useFocusFirstInvalid(attempt, Object.keys(formik.errors).sort().join('|'))

  const isVerifying = formik.isSubmitting || verifyMutation.isPending
  const isResending = resendMutation.isPending
  const isBusy = isVerifying || isResending
  const codeError =
    formik.touched.code || attempt > 0 ? formik.errors.code : undefined

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    setAttempt((current) => current + 1)
    formik.handleSubmit(event)
  }

  const handleResend = async () => {
    setFeedback(null)
    try {
      await resendMutation.mutateAsync(email)
      formik.setFieldValue('code', '')
      toast.success(t('ver.resentToast'))
    } catch (error) {
      const apiError = toApiError(error)
      setFeedback({
        code: apiError.code,
        minutes: retryMinutes(apiError),
        source: 'resend',
      })
    }
  }

  const renderFeedback = () => {
    if (!feedback) {
      return null
    }

    const { code, source } = feedback

    if (code === 'code_invalid') {
      return (
        <AuthAlert
          variant="danger"
          title={t('ver.invalidTitle')}
          body={t('ver.invalidBody')}
        />
      )
    }

    if (code === 'code_expired') {
      return (
        <AuthAlert
          variant="danger"
          icon={<AuthAlertIcon name="clock" />}
          title={t('ver.expiredTitle')}
          body={t('ver.expiredBody')}
          actions={
            <Button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={() => void handleResend()}
              disabled={isBusy}
            >
              {t('ver.expiredRetry')}
            </Button>
          }
        />
      )
    }

    if (code === 'code_locked') {
      return (
        <AuthAlert
          variant="danger"
          icon={<AuthAlertIcon name="lock" />}
          title={t('ver.lockedTitle')}
          body={t('ver.lockedBody')}
          actions={
            <Button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={() => void handleResend()}
              disabled={isBusy}
            >
              {t('ver.lockedRetry')}
            </Button>
          }
        />
      )
    }

    if (code === 'rate_limited') {
      return source === 'resend' ? (
        <AuthAlert
          variant="warn"
          icon={<AuthAlertIcon name="clock" />}
          title={t('ver.resendRateTitle')}
          body={t('ver.resendRateBody', { minutes: feedback.minutes ?? 15 })}
        />
      ) : (
        <AuthAlert
          variant="warn"
          icon={<AuthAlertIcon name="clock" />}
          title={t('error.rate_limited.title')}
          body={t('error.rate_limited.body')}
        />
      )
    }

    if (code === 'email_delivery_failed') {
      return (
        <AuthAlert
          variant="danger"
          title={t('ver.resendDeliveryTitle')}
          body={t('ver.resendDeliveryBody')}
          actions={
            <Button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={() => void handleResend()}
              disabled={isBusy}
            >
              {t('ver.resendRetry')}
            </Button>
          }
        />
      )
    }

    const keys = errorCopyKeys(code)
    return (
      <AuthAlert
        variant="danger"
        title={t(keys.titleKey, { defaultValue: t('error.unexpected_error.title') })}
        body={t(keys.bodyKey, { defaultValue: t('error.unexpected_error.body') })}
      />
    )
  }

  const changeEmailHref = appendReturnUrl(
    `/register?email=${encodeURIComponent(email)}`,
    returnUrl,
  )

  return (
    <>
      {renderFeedback()}
      {isVerifying ? (
        <AuthAlert
          variant="info"
          icon={<AuthAlertIcon name="info" />}
          title={t('ver.submitting')}
          body={t('ver.loadingNote')}
        />
      ) : null}

      <EmailChip label={t('ver.sentTo')} email={email} />

      <ErrorSummary
        items={
          attempt > 0 && formik.errors.code
            ? [{ field: 'code', id: 'verCode', message: formik.errors.code }]
            : []
        }
      />

      <Form onSubmit={handleSubmit} aria-busy={isVerifying}>
        <CodeInput
          id="verCode"
          name="code"
          value={formik.values.code}
          error={codeError}
          disabled={isBusy}
          metaRight={t('ver.expires')}
          onChange={(value) => void formik.setFieldValue('code', value)}
          onBlur={() => void formik.setFieldTouched('code', true)}
        />

        <div className="auth-note">
          <FiShield className="ic" aria-hidden="true" />
          <span>
            {t('ver.accountNote')} {t('ver.oldCodeNote')}
          </span>
        </div>

        <Button
          className="btn btn-primary btn-block"
          type="submit"
          disabled={isBusy}
          aria-busy={isVerifying}
        >
          {isVerifying ? (
            <>
              <span className="spinner" aria-hidden="true" />
              <span>{t('ver.submitting')}</span>
            </>
          ) : (
            t('ver.submit')
          )}
        </Button>
      </Form>

      <FormActions className="actions-row" style={{ marginTop: 10 }}>
        <Button
          type="button"
          className="btn btn-ghost btn-block"
          onClick={() => void handleResend()}
          disabled={isBusy}
          aria-busy={isResending}
        >
          {isResending ? (
            <>
              <span className="spinner" aria-hidden="true" />
              <span>{t('ver.resending')}</span>
            </>
          ) : (
            <>
              <FiRefreshCw className="ic" aria-hidden="true" />
              <span>{t('ver.resend')}</span>
            </>
          )}
        </Button>
      </FormActions>

      <FormFooter>
        <Link className="btn-link" to={changeEmailHref}>
          {t('ver.change')}
        </Link>
      </FormFooter>
    </>
  )
}
