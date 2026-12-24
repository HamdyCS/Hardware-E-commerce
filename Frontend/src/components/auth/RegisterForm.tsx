import { useMemo, useState, type FormEvent } from 'react'
import { useFormik } from 'formik'
import * as Yup from 'yup'
import { Link, useNavigate } from 'react-router'
import { useTranslation } from 'react-i18next'
import { toast } from 'sonner'
import { FiSmartphone } from 'react-icons/fi'
import { AuthAlert } from '@/components/auth/AuthAlert'
import { ErrorSummary } from '@/components/auth/ErrorSummary'
import { FormField } from '@/components/auth/FormField'
import { describedBy } from '@/lib/a11y'
import { PasswordField } from '@/components/auth/PasswordField'
import { GoogleButton } from '@/components/auth/GoogleButton'
import { Input } from '@/components/ui/input'
import { Button } from '@/components/ui/button'
import { Form, FormFooter } from '@/components/ui/form'
import { useFocusFirstInvalid } from '@/hooks/useFocusFirstInvalid'
import {
  useGoogleSignIn,
  useRegister,
  useResendRegistration,
} from '@/hooks/useAuth'
import { buildVerifyEmailUrl } from '@/services/authService'
import { toApiError, retryMinutes } from '@/lib/apiError'
import { errorCopyKeys } from '@/lib/authErrorCopy'
import { buildSignInUrl } from '@/lib/navigation'
import type { RegisterRequest } from '@/types/auth'

interface RegisterFormProps {
  returnUrl: string | null
  initialEmail?: string
}

interface BannerState {
  code: string
  minutes?: number
}

const fieldIds: Record<string, string> = {
  fullName: 'regName',
  email: 'regEmail',
  password: 'regPw',
}

function localizeServerFieldError(
  field: string,
  values: RegisterRequest,
  t: (key: string) => string,
): string {
  if (field === 'fullName') {
    return values.fullName.trim().length === 0 ? t('err.nameReq') : t('err.nameMax')
  }
  if (field === 'email') {
    return values.email.trim().length === 0 ? t('err.emailReq') : t('err.emailFmt')
  }
  if (field === 'password') {
    if (values.password.length === 0) {
      return t('err.pwReq')
    }
    return values.password.length > 128 ? t('err.pwMax') : t('err.pwMin')
  }
  return t('err.generic')
}

export function RegisterForm({ returnUrl, initialEmail = '' }: RegisterFormProps) {
  const { t } = useTranslation('auth')
  const navigate = useNavigate()
  const registerMutation = useRegister()
  const resendMutation = useResendRegistration()
  const google = useGoogleSignIn(returnUrl)
  const [attempt, setAttempt] = useState(0)
  const [banner, setBanner] = useState<BannerState | null>(null)
  const [retryingDelivery, setRetryingDelivery] = useState(false)

  const validationSchema = useMemo(
    () =>
      Yup.object({
        fullName: Yup.string()
          .trim()
          .required(t('err.nameReq'))
          .max(200, t('err.nameMax')),
        email: Yup.string()
          .trim()
          .required(t('err.emailReq'))
          .email(t('err.emailFmt'))
          .max(320, t('err.emailFmt')),
        password: Yup.string()
          .required(t('err.pwReq'))
          .min(8, t('err.pwMin'))
          .max(128, t('err.pwMax')),
      }),
    [t],
  )

  const formik = useFormik<RegisterRequest>({
    initialValues: { fullName: '', email: initialEmail, password: '' },
    validationSchema,
    onSubmit: async (values) => {
      setBanner(null)
      try {
        const payload: RegisterRequest = {
          fullName: values.fullName.trim(),
          email: values.email.trim().toLowerCase(),
          password: values.password,
        }
        const result = await registerMutation.mutateAsync(payload)
        toast.success(t('toast.codeSent'))
        navigate(buildVerifyEmailUrl(result.email, returnUrl), { replace: true })
      } catch (error) {
        const apiError = toApiError(error)
        if (apiError.code === 'validation_failed' && Object.keys(apiError.errors).length > 0) {
          const mapped: Record<string, string> = {}
          for (const field of Object.keys(apiError.errors)) {
            if (field in fieldIds) {
              mapped[field] = localizeServerFieldError(field, values, t)
            }
          }
          if (Object.keys(mapped).length > 0) {
            formik.setErrors(mapped)
            return
          }
        }

        setBanner({
          code: apiError.code,
          minutes: retryMinutes(apiError),
        })
      }
    },
  })

  const errorsKey = Object.keys(formik.errors).sort().join('|')
  useFocusFirstInvalid(attempt, errorsKey)

  const isBusy = formik.isSubmitting || registerMutation.isPending
  const showFieldError = (field: 'fullName' | 'email' | 'password'): string | undefined => {
    if (formik.touched[field] || attempt > 0) {
      return formik.errors[field]
    }
    return undefined
  }

  const summaryItems =
    attempt > 0
      ? (['fullName', 'email', 'password'] as const)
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

  const retryDelivery = async () => {
    setRetryingDelivery(true)
    try {
      await resendMutation.mutateAsync(formik.values.email.trim().toLowerCase())
      toast.success(t('toast.codeSent'))
      navigate(buildVerifyEmailUrl(formik.values.email, returnUrl), { replace: true })
    } catch (error) {
      const apiError = toApiError(error)
      setBanner({ code: apiError.code, minutes: retryMinutes(apiError) })
    } finally {
      setRetryingDelivery(false)
    }
  }

  const clearBanner = () => setBanner(null)

  const signInWithEmailUrl = buildSignInUrl({
    email: formik.values.email,
    returnUrl,
  })
  const forgotWithEmailUrl = (() => {
    const email = formik.values.email.trim().toLowerCase()
    return email
      ? `/forgot-password?email=${encodeURIComponent(email)}`
      : '/forgot-password'
  })()

  const renderBanner = () => {
    if (!banner) {
      return null
    }

    if (banner.code === 'email_in_use') {
      return (
        <AuthAlert
          variant="danger"
          title={t('reg.emailInUseTitle')}
          body={t('reg.emailInUseBody')}
          actions={
            <>
              <Button
                type="button"
                className="btn btn-primary btn-sm"
                onClick={() => navigate(signInWithEmailUrl)}
              >
                {t('reg.emailInUseSignin')}
              </Button>
              <Button
                type="button"
                className="btn btn-ghost btn-sm"
                onClick={() => navigate(forgotWithEmailUrl)}
              >
                {t('reg.emailInUseForgot')}
              </Button>
            </>
          }
        />
      )
    }

    if (banner.code === 'rate_limited') {
      return (
        <AuthAlert
          variant="warn"
          title={t('reg.rateTitle')}
          body={t('reg.rateBody', { minutes: banner.minutes ?? 15 })}
          actions={
            <Button type="button" className="btn btn-ghost btn-sm" onClick={clearBanner}>
              {t('reg.retry')}
            </Button>
          }
        />
      )
    }

    if (banner.code === 'email_delivery_failed') {
      return (
        <AuthAlert
          variant="danger"
          title={t('reg.deliveryTitle')}
          body={t('reg.deliveryBody')}
          actions={
            <Button
              type="button"
              className="btn btn-primary btn-sm"
              onClick={() => void retryDelivery()}
              disabled={retryingDelivery}
            >
              {retryingDelivery ? <span className="spinner" aria-hidden="true" /> : null}
              <span>{t('reg.deliveryRetry')}</span>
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
          <Button type="button" className="btn btn-ghost btn-sm" onClick={clearBanner}>
            {t('reg.retry')}
          </Button>
        }
      />
    )
  }

  return (
    <>
      {renderBanner()}
      {isBusy ? (
        <AuthAlert
          variant="info"
          title={t('reg.submitting')}
          body={t('reg.loadingNote')}
        />
      ) : null}
      <ErrorSummary items={summaryItems} />

      <Form onSubmit={handleSubmit} aria-busy={isBusy}>
        <FormField
          id="regName"
          label={t('field.name')}
          error={showFieldError('fullName')}
        >
          <Input
            id="regName"
            name="fullName"
            type="text"
            value={formik.values.fullName}
            placeholder={t('field.namePh')}
            autoComplete="name"
            required
            aria-required="true"
            aria-invalid={showFieldError('fullName') ? true : undefined}
            aria-describedby={describedBy('regName', {
              error: Boolean(showFieldError('fullName')),
            })}
            disabled={isBusy}
            onChange={formik.handleChange}
            onBlur={formik.handleBlur}
          />
        </FormField>

        <FormField
          id="regEmail"
          label={t('field.email')}
          error={showFieldError('email')}
        >
          <Input
            id="regEmail"
            name="email"
            type="email"
            value={formik.values.email}
            placeholder={t('field.emailPh')}
            autoComplete="email"
            inputMode="email"
            required
            aria-required="true"
            aria-invalid={showFieldError('email') ? true : undefined}
            aria-describedby={describedBy('regEmail', {
              error: Boolean(showFieldError('email')),
            })}
            disabled={isBusy}
            onChange={formik.handleChange}
            onBlur={formik.handleBlur}
          />
        </FormField>

        <PasswordField
          id="regPw"
          name="password"
          label={t('field.password')}
          value={formik.values.password}
          placeholder={t('field.passwordPh')}
          hint={t('reg.pwHint')}
          autoComplete="new-password"
          disabled={isBusy}
          error={showFieldError('password')}
          onChange={(value) => void formik.setFieldValue('password', value)}
          onBlur={() => void formik.setFieldTouched('password', true)}
        />

        <div className="auth-note">
          <FiSmartphone className="ic" aria-hidden="true" />
          <span>{t('reg.phoneNote')}</span>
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
              <span>{t('reg.submitting')}</span>
            </>
          ) : (
            t('reg.submit')
          )}
        </Button>
      </Form>

      <div className="divider">{t('reg.or')}</div>

      <GoogleButton
        onClick={google.start}
        loading={google.isRedirecting}
        disabled={isBusy}
        label={t('reg.google')}
      />
      <p className="google-note">{t('reg.googleNote')}</p>

      <FormFooter>
        <span>{t('reg.have')}</span>
        <Link className="btn-link" to={signInWithEmailUrl}>
          {t('reg.signin')}
        </Link>
      </FormFooter>
    </>
  )
}
