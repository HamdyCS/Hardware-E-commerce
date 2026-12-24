import { useMemo, useState, type FormEvent } from 'react'
import { useFormik } from 'formik'
import * as Yup from 'yup'
import { Link, useNavigate } from 'react-router'
import { useTranslation } from 'react-i18next'
import { AuthAlert, AuthAlertIcon } from '@/components/auth/AuthAlert'
import { ErrorSummary } from '@/components/auth/ErrorSummary'
import { FormField } from '@/components/auth/FormField'
import { describedBy } from '@/lib/a11y'
import { PasswordField } from '@/components/auth/PasswordField'
import { Input } from '@/components/ui/input'
import { Button } from '@/components/ui/button'
import { Form, FormFooter } from '@/components/ui/form'
import { useSignInEmail } from '@/hooks/useAuth'
import { useFocusFirstInvalid } from '@/hooks/useFocusFirstInvalid'
import { toApiError, retryMinutes } from '@/lib/apiError'
import { errorCopyKeys } from '@/lib/authErrorCopy'
import { sanitizeReturnUrl } from '@/lib/navigation'
import type { SignInStep1Request } from '@/types/auth'

interface BannerState {
  code: string
  minutes?: number
}

const fieldIds: Record<string, string> = {
  email: 'siEmail',
  password: 'siPw',
}

export function SignInEmailForm({
  initialEmail,
  returnUrl,
}: {
  initialEmail: string
  returnUrl: string | null
}) {
  const { t } = useTranslation('auth')
  const navigate = useNavigate()
  const signInMutation = useSignInEmail()
  const [attempt, setAttempt] = useState(0)
  const [banner, setBanner] = useState<BannerState | null>(null)

  const validationSchema = useMemo(
    () =>
      Yup.object({
        email: Yup.string()
          .trim()
          .required(t('err.emailReq'))
          .email(t('err.emailFmt'))
          .max(320, t('err.emailFmt')),
        password: Yup.string().required(t('err.pwReq')),
      }),
    [t],
  )

  const formik = useFormik<SignInStep1Request>({
    initialValues: { email: initialEmail, password: '' },
    validationSchema,
    onSubmit: async (values) => {
      setBanner(null)
      try {
        const payload: SignInStep1Request = {
          email: values.email.trim().toLowerCase(),
          password: values.password,
        }
        const result = await signInMutation.mutateAsync(payload)
        const email = values.email.trim().toLowerCase()
        const expires = result.expiresInSeconds > 0 ? result.expiresInSeconds : 600
        const params = new URLSearchParams({ email, expires: String(expires) })
        if (returnUrl) {
          params.set('returnUrl', sanitizeReturnUrl(returnUrl))
        }
        navigate(`/sign-in/verify?${params.toString()}`)
      } catch (error) {
        const apiError = toApiError(error)
        if (
          apiError.code === 'validation_failed' &&
          Object.keys(apiError.errors).length > 0
        ) {
          const mapped: Record<string, string> = {}
          if ('email' in apiError.errors) {
            mapped.email =
              values.email.trim().length === 0 ? t('err.emailReq') : t('err.emailFmt')
          }
          if ('password' in apiError.errors) {
            mapped.password = t('err.pwReq')
          }
          if (Object.keys(mapped).length > 0) {
            formik.setErrors(mapped)
            return
          }
        }
        setBanner({ code: apiError.code, minutes: retryMinutes(apiError) })
      }
    },
  })

  const isBusy = formik.isSubmitting || signInMutation.isPending

  useFocusFirstInvalid(attempt, Object.keys(formik.errors).sort().join('|'))

  const showError = (field: 'email' | 'password'): string | undefined =>
    formik.touched[field] || attempt > 0 ? formik.errors[field] : undefined

  const summaryItems =
    attempt > 0
      ? (['email', 'password'] as const)
          .filter((field) => Boolean(formik.errors[field]))
          .map((field) => ({
            field,
            id: fieldIds[field],
            message: formik.errors[field] as string,
          }))
      : []

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    setAttempt((current) => current + 1)
    formik.handleSubmit(event)
  }

  const emailValue = formik.values.email.trim().toLowerCase()
  const forgotHref = emailValue
    ? `/forgot-password?email=${encodeURIComponent(emailValue)}`
    : '/forgot-password'

  const retryStepOne = () => {
    setBanner(null)
    setAttempt((current) => current + 1)
    void formik.submitForm()
  }

  const renderBanner = () => {
    if (!banner) {
      return null
    }

    if (banner.code === 'invalid_credentials') {
      return (
        <AuthAlert
          variant="danger"
          title={t('si.invalidTitle')}
          body={t('si.invalidBody')}
        />
      )
    }

    if (banner.code === 'rate_limited') {
      return (
        <AuthAlert
          variant="warn"
          icon={<AuthAlertIcon name="clock" />}
          title={t('si.rateTitle')}
          body={t('si.rateBody', { minutes: banner.minutes ?? 15 })}
        />
      )
    }

    if (banner.code === 'email_delivery_failed') {
      return (
        <AuthAlert
          variant="danger"
          title={t('si.deliveryTitle')}
          body={t('si.deliveryBody')}
          actions={
            <Button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={retryStepOne}
              disabled={isBusy}
            >
              {t('si.deliveryRetry')}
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
          <Button
            type="button"
            className="btn btn-ghost btn-sm"
            onClick={() => setBanner(null)}
          >
            {t('reg.retry')}
          </Button>
        }
      />
    )
  }

  return (
    <>
      {renderBanner()}
      <ErrorSummary items={summaryItems} />

      <Form onSubmit={handleSubmit} aria-busy={isBusy}>
        <FormField id="siEmail" label={t('field.email')} error={showError('email')}>
          <Input
            id="siEmail"
            name="email"
            type="email"
            value={formik.values.email}
            placeholder={t('field.emailPh')}
            autoComplete="email"
            inputMode="email"
            required
            aria-required="true"
            aria-invalid={showError('email') ? true : undefined}
            aria-describedby={describedBy('siEmail', {
              error: Boolean(showError('email')),
            })}
            disabled={isBusy}
            onChange={formik.handleChange}
            onBlur={formik.handleBlur}
          />
        </FormField>

        <PasswordField
          id="siPw"
          name="password"
          label={t('field.password')}
          value={formik.values.password}
          placeholder={t('field.passwordPh')}
          autoComplete="current-password"
          disabled={isBusy}
          error={showError('password')}
          onChange={(value) => void formik.setFieldValue('password', value)}
          onBlur={() => void formik.setFieldTouched('password', true)}
        />

        <FormFooter className="end">
          <Link className="btn-link" to={forgotHref}>
            {t('si.forgot')}
          </Link>
        </FormFooter>

        <Button
          className="btn btn-primary btn-block"
          type="submit"
          disabled={isBusy}
          aria-busy={isBusy}
        >
          {isBusy ? (
            <>
              <span className="spinner" aria-hidden="true" />
              <span>{t('si.submitting')}</span>
            </>
          ) : (
            t('si.submit')
          )}
        </Button>
      </Form>
    </>
  )
}
