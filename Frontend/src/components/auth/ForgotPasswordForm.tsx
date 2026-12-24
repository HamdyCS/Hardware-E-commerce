import { useMemo, useState, type FormEvent } from 'react'
import { useFormik } from 'formik'
import * as Yup from 'yup'
import { useNavigate } from 'react-router'
import { useTranslation } from 'react-i18next'
import { FiMail, FiShield } from 'react-icons/fi'
import { AuthAlert, AuthAlertIcon } from '@/components/auth/AuthAlert'
import { AuthCard } from '@/components/auth/AuthCard'
import { ErrorSummary } from '@/components/auth/ErrorSummary'
import { FormField } from '@/components/auth/FormField'
import { describedBy } from '@/lib/a11y'
import { ResultPanel } from '@/components/auth/ResultPanel'
import { Input } from '@/components/ui/input'
import { Button } from '@/components/ui/button'
import { Form, FormFooter } from '@/components/ui/form'
import { useForgotPassword } from '@/hooks/useAuth'
import { useFocusFirstInvalid } from '@/hooks/useFocusFirstInvalid'
import { toApiError, retryMinutes } from '@/lib/apiError'
import { errorCopyKeys } from '@/lib/authErrorCopy'
import { buildSignInUrl } from '@/lib/navigation'

interface BannerState {
  code: string
  minutes?: number
}

export function ForgotPasswordForm({ initialEmail }: { initialEmail: string }) {
  const { t } = useTranslation('auth')
  const navigate = useNavigate()
  const forgotMutation = useForgotPassword()
  const [attempt, setAttempt] = useState(0)
  const [banner, setBanner] = useState<BannerState | null>(null)
  const [submittedEmail, setSubmittedEmail] = useState<string | null>(null)

  const validationSchema = useMemo(
    () =>
      Yup.object({
        email: Yup.string()
          .trim()
          .required(t('err.emailReq'))
          .email(t('err.emailFmt'))
          .max(320, t('err.emailFmt')),
      }),
    [t],
  )

  const formik = useFormik<{ email: string }>({
    initialValues: { email: initialEmail },
    validationSchema,
    onSubmit: async (values) => {
      setBanner(null)
      const normalized = values.email.trim().toLowerCase()
      try {
        await forgotMutation.mutateAsync({ email: normalized })
        setSubmittedEmail(normalized)
      } catch (error) {
        const apiError = toApiError(error)
        if (
          apiError.code === 'validation_failed' &&
          Object.keys(apiError.errors).length > 0
        ) {
          formik.setErrors({
            email:
              values.email.trim().length === 0 ? t('err.emailReq') : t('err.emailFmt'),
          })
          return
        }
        setBanner({ code: apiError.code, minutes: retryMinutes(apiError) })
      }
    },
  })

  useFocusFirstInvalid(attempt, Object.keys(formik.errors).sort().join('|'))

  const isBusy = formik.isSubmitting || forgotMutation.isPending
  const email = formik.values.email.trim().toLowerCase()
  const resetHref = email
    ? `/reset-password?email=${encodeURIComponent(email)}`
    : '/reset-password'

  if (submittedEmail) {
    return (
      <ResultPanel
        icon={<FiMail />}
        title={t('fp.successTitle')}
        body={t('fp.successBody', { email: submittedEmail })}
      >
        <div className="auth-note">
          <FiShield className="ic" aria-hidden="true" />
          <span>{t('fp.successNote')}</span>
        </div>
        <div className="gate-actions">
          <Button
            type="button"
            className="btn btn-primary btn-block"
            onClick={() =>
              navigate(`/reset-password?email=${encodeURIComponent(submittedEmail)}`)
            }
          >
            {t('fp.enterCode')}
          </Button>
          <Button
            type="button"
            className="btn btn-ghost btn-block"
            onClick={() => navigate(buildSignInUrl({ email: submittedEmail }))}
          >
            {t('fp.back')}
          </Button>
        </div>
      </ResultPanel>
    )
  }

  const emailError =
    formik.touched.email || attempt > 0 ? formik.errors.email : undefined

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    setAttempt((current) => current + 1)
    formik.handleSubmit(event)
  }

  const retry = () => {
    setBanner(null)
    setAttempt((current) => current + 1)
    void formik.submitForm()
  }

  const renderBanner = () => {
    if (!banner) {
      return null
    }

    if (banner.code === 'rate_limited') {
      return (
        <AuthAlert
          variant="warn"
          icon={<AuthAlertIcon name="clock" />}
          title={t('fp.rateTitle')}
          body={t('fp.rateBody', { minutes: banner.minutes ?? 15 })}
          actions={
            <Button type="button" className="btn btn-ghost btn-sm" onClick={() => setBanner(null)}>
              {t('fp.retry')}
            </Button>
          }
        />
      )
    }

    if (banner.code === 'network_error') {
      return (
        <AuthAlert
          variant="danger"
          title={t('fp.networkTitle')}
          body={t('fp.networkBody')}
          actions={
            <Button type="button" className="btn btn-primary btn-sm" onClick={retry}>
              {t('fp.retry')}
            </Button>
          }
        />
      )
    }

    const keys = errorCopyKeys(banner.code)
    return (
      <AuthAlert
        variant="danger"
        title={t(keys.titleKey, { defaultValue: t('error.unexpected_error.title') })}
        body={t(keys.bodyKey, { defaultValue: t('error.unexpected_error.body') })}
        actions={
          <Button type="button" className="btn btn-ghost btn-sm" onClick={() => setBanner(null)}>
            {t('fp.retry')}
          </Button>
        }
      />
    )
  }

  return (
    <AuthCard title={t('fp.title')} lede={t('fp.lede')}>
      {renderBanner()}

      <ErrorSummary
        items={
          attempt > 0 && formik.errors.email
            ? [{ field: 'email', id: 'fpEmail', message: formik.errors.email }]
            : []
        }
      />

      <Form onSubmit={handleSubmit} aria-busy={isBusy}>
        <FormField id="fpEmail" label={t('field.email')} error={emailError}>
          <Input
            id="fpEmail"
            name="email"
            type="email"
            value={formik.values.email}
            placeholder={t('field.emailPh')}
            autoComplete="email"
            inputMode="email"
            required
            aria-required="true"
            aria-invalid={emailError ? true : undefined}
            aria-describedby={describedBy('fpEmail', { error: Boolean(emailError) })}
            disabled={isBusy}
            onChange={formik.handleChange}
            onBlur={formik.handleBlur}
          />
        </FormField>

        <Button
          className="btn btn-primary btn-block"
          type="submit"
          disabled={isBusy}
          aria-busy={isBusy}
        >
          {isBusy ? (
            <>
              <span className="spinner" aria-hidden="true" />
              <span>{t('fp.submitting')}</span>
            </>
          ) : (
            t('fp.submit')
          )}
        </Button>
      </Form>

      <FormFooter>
        <span>{t('fp.alreadyHaveCode')}</span>
        <Button
          type="button"
          className="btn-link"
          onClick={() => navigate(resetHref)}
        >
          {t('fp.enterExisting')}
        </Button>
      </FormFooter>

      <FormFooter>
        <Button
          type="button"
          className="btn-link"
          onClick={() => navigate(buildSignInUrl())}
        >
          {t('fp.back')}
        </Button>
      </FormFooter>
    </AuthCard>
  )
}
