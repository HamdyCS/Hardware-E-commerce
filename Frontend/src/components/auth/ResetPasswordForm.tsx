import { useMemo, useState, type FormEvent } from 'react'
import { useFormik } from 'formik'
import * as Yup from 'yup'
import { Link, useNavigate } from 'react-router'
import { useTranslation } from 'react-i18next'
import { toast } from 'sonner'
import { FiCheckCircle, FiRefreshCw, FiShield } from 'react-icons/fi'
import { AuthAlert, AuthAlertIcon } from '@/components/auth/AuthAlert'
import { AuthCard } from '@/components/auth/AuthCard'
import { CodeInput } from '@/components/auth/CodeInput'
import { ErrorSummary, type ErrorSummaryItem } from '@/components/auth/ErrorSummary'
import { FormField } from '@/components/auth/FormField'
import { describedBy } from '@/lib/a11y'
import { PasswordField } from '@/components/auth/PasswordField'
import { ResultPanel } from '@/components/auth/ResultPanel'
import { Input } from '@/components/ui/input'
import { Button } from '@/components/ui/button'
import { Form, FormActions, FormFooter } from '@/components/ui/form'
import { useForgotPassword, useResetPassword } from '@/hooks/useAuth'
import { useFocusFirstInvalid } from '@/hooks/useFocusFirstInvalid'
import { toApiError, retryMinutes } from '@/lib/apiError'
import { errorCopyKeys } from '@/lib/authErrorCopy'
import { buildSignInUrl } from '@/lib/navigation'

interface ResetFormValues {
  email: string
  code: string
  newPassword: string
  confirmPassword: string
}

interface BannerState {
  code: string
  minutes?: number
}

const fieldIds: Record<string, string> = {
  email: 'rpEmail',
  code: 'rpCode',
  newPassword: 'rpPw',
  confirmPassword: 'rpConfirm',
}

export function ResetPasswordForm({ initialEmail }: { initialEmail: string }) {
  const { t } = useTranslation('auth')
  const navigate = useNavigate()
  const resetMutation = useResetPassword()
  const forgotMutation = useForgotPassword()
  const [attempt, setAttempt] = useState(0)
  const [banner, setBanner] = useState<BannerState | null>(null)
  const [successEmail, setSuccessEmail] = useState<string | null>(null)

  const validationSchema = useMemo(
    () =>
      Yup.object({
        email: Yup.string()
          .trim()
          .required(t('err.emailReq'))
          .email(t('err.emailFmt'))
          .max(320, t('err.emailFmt')),
        code: Yup.string()
          .required(t('err.codeReq'))
          .matches(/^\d{6}$/, t('err.codeFmt')),
        newPassword: Yup.string()
          .required(t('err.pwReq'))
          .min(8, t('err.pwMin'))
          .max(128, t('err.pwMax')),
        confirmPassword: Yup.string()
          .required(t('err.confirmReq'))
          .oneOf([Yup.ref('newPassword')], t('err.confirmMatch')),
      }),
    [t],
  )

  const formik = useFormik<ResetFormValues>({
    initialValues: {
      email: initialEmail,
      code: '',
      newPassword: '',
      confirmPassword: '',
    },
    validationSchema,
    onSubmit: async (values) => {
      setBanner(null)
      const normalizedEmail = values.email.trim().toLowerCase()
      try {
        await resetMutation.mutateAsync({
          email: normalizedEmail,
          code: values.code,
          newPassword: values.newPassword,
        })
        setSuccessEmail(normalizedEmail)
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
          if ('code' in apiError.errors) {
            mapped.code = values.code.length === 0 ? t('err.codeReq') : t('err.codeFmt')
          }
          if ('newPassword' in apiError.errors) {
            mapped.newPassword =
              values.newPassword.length === 0
                ? t('err.pwReq')
                : values.newPassword.length > 128
                  ? t('err.pwMax')
                  : t('err.pwMin')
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

  const isSubmitting = formik.isSubmitting || resetMutation.isPending
  const isRequestingNew = forgotMutation.isPending
  const isBusy = isSubmitting || isRequestingNew

  useFocusFirstInvalid(attempt, Object.keys(formik.errors).sort().join('|'))

  const showError = (field: keyof ResetFormValues): string | undefined =>
    formik.touched[field] || attempt > 0 ? formik.errors[field] : undefined

  const summaryItems: ErrorSummaryItem[] =
    attempt > 0
      ? (['email', 'code', 'newPassword', 'confirmPassword'] as const)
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

  const requestNewCode = async () => {
    const email = formik.values.email.trim().toLowerCase()
    if (!email) {
      setAttempt((current) => current + 1)
      formik.setFieldTouched('email', true)
      return
    }

    setBanner(null)
    try {
      await forgotMutation.mutateAsync({ email })
      toast.success(t('rp.newCodeSentToast'))
      formik.setFieldValue('code', '')
    } catch (error) {
      const apiError = toApiError(error)
      if (apiError.code === 'rate_limited') {
        setBanner({ code: 'resend_rate_limited', minutes: retryMinutes(apiError) })
      } else if (apiError.code === 'validation_failed') {
        setAttempt((current) => current + 1)
        formik.setErrors({ email: t('err.emailFmt') })
      } else {
        setBanner({ code: apiError.code, minutes: retryMinutes(apiError) })
      }
    }
  }

  if (successEmail) {
    return (
      <ResultPanel
        icon={<FiCheckCircle />}
        iconTone="ok"
        title={t('rp.successTitle')}
        body={t('rp.successBody')}
      >
        <div className="gate-actions">
          <Button
            type="button"
            className="btn btn-primary btn-block"
            onClick={() =>
              navigate(buildSignInUrl({ notice: 'password_reset', email: successEmail }))
            }
          >
            {t('rp.goSignin')}
          </Button>
        </div>
      </ResultPanel>
    )
  }

  const renderBanner = () => {
    if (!banner) {
      return null
    }

    if (banner.code === 'code_invalid') {
      return (
        <AuthAlert
          variant="danger"
          title={t('rp.invalidTitle')}
          body={t('rp.invalidBody')}
        />
      )
    }

    if (banner.code === 'code_expired') {
      return (
        <AuthAlert
          variant="danger"
          icon={<AuthAlertIcon name="clock" />}
          title={t('rp.expiredTitle')}
          body={t('rp.expiredBody')}
          actions={
            <Button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={() => void requestNewCode()}
              disabled={isBusy}
            >
              {t('rp.requestNew')}
            </Button>
          }
        />
      )
    }

    if (banner.code === 'code_locked') {
      return (
        <AuthAlert
          variant="danger"
          icon={<AuthAlertIcon name="lock" />}
          title={t('rp.lockedTitle')}
          body={t('rp.lockedBody')}
          actions={
            <Button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={() => void requestNewCode()}
              disabled={isBusy}
            >
              {t('rp.requestNew')}
            </Button>
          }
        />
      )
    }

    if (banner.code === 'resend_rate_limited') {
      return (
        <AuthAlert
          variant="warn"
          icon={<AuthAlertIcon name="clock" />}
          title={t('rp.resendRateTitle')}
          body={t('rp.resendRateBody', { minutes: banner.minutes ?? 15 })}
        />
      )
    }

    if (banner.code === 'rate_limited') {
      return (
        <AuthAlert
          variant="warn"
          icon={<AuthAlertIcon name="clock" />}
          title={t('error.rate_limited.title')}
          body={t('error.rate_limited.body')}
        />
      )
    }

    const keys = errorCopyKeys(banner.code)
    return (
      <AuthAlert
        variant="danger"
        title={t(keys.titleKey, { defaultValue: t('error.unexpected_error.title') })}
        body={t(keys.bodyKey, { defaultValue: t('error.unexpected_error.body') })}
      />
    )
  }

  const signInHref = buildSignInUrl({
    email: formik.values.email.trim().toLowerCase() || undefined,
  })

  return (
    <AuthCard title={t('rp.title')} lede={t('rp.lede')}>
      {renderBanner()}
      {isSubmitting ? (
        <AuthAlert
          variant="info"
          icon={<AuthAlertIcon name="info" />}
          title={t('rp.submitting')}
          body={t('rp.sessionNote')}
        />
      ) : null}

      <ErrorSummary items={summaryItems} />

      <Form onSubmit={handleSubmit} aria-busy={isBusy}>
        <FormField id="rpEmail" label={t('rp.emailLabel')} error={showError('email')}>
          <Input
            id="rpEmail"
            name="email"
            type="email"
            value={formik.values.email}
            placeholder={t('field.emailPh')}
            autoComplete="email"
            inputMode="email"
            required
            aria-required="true"
            aria-invalid={showError('email') ? true : undefined}
            aria-describedby={describedBy('rpEmail', {
              error: Boolean(showError('email')),
            })}
            disabled={isBusy}
            onChange={formik.handleChange}
            onBlur={formik.handleBlur}
          />
        </FormField>

        <CodeInput
          id="rpCode"
          name="code"
          label={t('rp.codeLabel')}
          value={formik.values.code}
          error={showError('code')}
          disabled={isBusy}
          metaRight={t('ver.expires')}
          onChange={(value) => void formik.setFieldValue('code', value)}
          onBlur={() => void formik.setFieldTouched('code', true)}
        />

        <PasswordField
          id="rpPw"
          name="newPassword"
          label={t('rp.newPw')}
          value={formik.values.newPassword}
          placeholder={t('field.passwordPh')}
          hint={t('rp.pwHint')}
          autoComplete="new-password"
          disabled={isBusy}
          error={showError('newPassword')}
          onChange={(value) => void formik.setFieldValue('newPassword', value)}
          onBlur={() => void formik.setFieldTouched('newPassword', true)}
        />

        <PasswordField
          id="rpConfirm"
          name="confirmPassword"
          label={t('rp.confirm')}
          value={formik.values.confirmPassword}
          placeholder={t('field.confirmPh')}
          autoComplete="new-password"
          disabled={isBusy}
          error={showError('confirmPassword')}
          onChange={(value) => void formik.setFieldValue('confirmPassword', value)}
          onBlur={() => void formik.setFieldTouched('confirmPassword', true)}
        />

        <div className="auth-note">
          <FiShield className="ic" aria-hidden="true" />
          <span>{t('rp.sessionNote')}</span>
        </div>

        <Button
          className="btn btn-primary btn-block"
          type="submit"
          disabled={isBusy}
          aria-busy={isSubmitting}
        >
          {isSubmitting ? (
            <>
              <span className="spinner" aria-hidden="true" />
              <span>{t('rp.submitting')}</span>
            </>
          ) : (
            t('rp.submit')
          )}
        </Button>
      </Form>

      <FormActions style={{ marginTop: 10 }}>
        <Button
          type="button"
          className="btn btn-ghost btn-block"
          onClick={() => void requestNewCode()}
          disabled={isBusy}
          aria-busy={isRequestingNew}
        >
          {isRequestingNew ? (
            <span className="spinner" aria-hidden="true" />
          ) : (
            <FiRefreshCw className="ic" aria-hidden="true" />
          )}
          <span>{t('rp.resend')}</span>
        </Button>
      </FormActions>

      <FormFooter>
        <Link className="btn-link" to={signInHref}>
          {t('rp.back')}
        </Link>
      </FormFooter>
    </AuthCard>
  )
}
