import { useTranslation } from 'react-i18next'
import { GoogleIcon } from './icons'
import { Button } from '@/components/ui/button'

export interface GoogleButtonProps {
  onClick: () => void
  loading?: boolean
  disabled?: boolean
  label?: string
}

export function GoogleButton({
  onClick,
  loading = false,
  disabled = false,
  label,
}: GoogleButtonProps) {
  const { t } = useTranslation('auth')
  const busy = loading

  return (
    <Button
      className="btn btn-google btn-block"
      type="button"
      onClick={onClick}
      disabled={busy || disabled}
      aria-busy={busy}
    >
      {busy ? (
        <>
          <span className="spinner" aria-hidden="true" />
          <span>{t('si.googleLoading')}</span>
        </>
      ) : (
        <>
          <GoogleIcon />
          <span>{label ?? t('si.google')}</span>
        </>
      )}
    </Button>
  )
}
