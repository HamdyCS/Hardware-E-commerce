import { useTranslation } from 'react-i18next'
import { FiAlertTriangle } from 'react-icons/fi'
import { Input } from '@/components/ui/input'
import { describedBy } from '@/lib/a11y'

export interface CodeInputProps {
  id: string
  name: string
  value: string
  onChange: (value: string) => void
  onBlur?: () => void
  label?: string
  error?: string
  disabled?: boolean
  metaLeft?: string
  metaRight?: string
}

export function CodeInput({
  id,
  name,
  value,
  onChange,
  onBlur,
  label,
  error,
  disabled,
  metaLeft,
  metaRight,
}: CodeInputProps) {
  const { t } = useTranslation('auth')

  return (
    <div className="field">
      <label htmlFor={id}>{label ?? t('field.code')}</label>
      <Input
        id={id}
        name={name}
        type="text"
        className="control code-control"
        value={value}
        placeholder={t('field.codePh')}
        inputMode="numeric"
        autoComplete="one-time-code"
        maxLength={6}
        pattern="[0-9]{6}"
        spellCheck={false}
        autoCapitalize="off"
        dir="ltr"
        required
        aria-required="true"
        aria-invalid={error ? true : undefined}
        aria-describedby={describedBy(id, { error: Boolean(error) })}
        disabled={disabled}
        onChange={(event) =>
          onChange(event.target.value.replace(/\D/g, '').slice(0, 6))
        }
        onBlur={onBlur}
      />
      <div className="code-meta">
        <span>{metaLeft ?? t('code.metaLeft')}</span>
        <span>{metaRight ?? t('ver.expires')}</span>
      </div>
      {error ? (
        <span className="field-err" id={`${id}-err`} role="alert">
          <FiAlertTriangle className="ic" aria-hidden="true" />
          <span>{error}</span>
        </span>
      ) : null}
    </div>
  )
}
