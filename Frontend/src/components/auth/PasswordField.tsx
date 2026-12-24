import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { FiEye, FiEyeOff } from 'react-icons/fi'
import { Input } from '@/components/ui/input'
import { FormField } from './FormField'
import { describedBy } from '@/lib/a11y'

export interface PasswordFieldProps {
  id: string
  name: string
  label: string
  value: string
  onChange: (value: string) => void
  onBlur?: () => void
  error?: string
  hint?: string
  placeholder?: string
  autoComplete?: string
  disabled?: boolean
  required?: boolean
}

export function PasswordField({
  id,
  name,
  label,
  value,
  onChange,
  onBlur,
  error,
  hint,
  placeholder,
  autoComplete = 'new-password',
  disabled,
  required = true,
}: PasswordFieldProps) {
  const { t } = useTranslation('auth')
  const [visible, setVisible] = useState(false)

  return (
    <FormField id={id} label={label} error={error} hint={hint}>
      <div className="pw-wrap">
        <Input
          id={id}
          name={name}
          type={visible ? 'text' : 'password'}
          value={value}
          placeholder={placeholder}
          autoComplete={autoComplete}
          required={required}
          aria-required={required}
          aria-invalid={error ? true : undefined}
          aria-describedby={describedBy(id, { hint: Boolean(hint), error: Boolean(error) })}
          disabled={disabled}
          onChange={(event) => onChange(event.target.value)}
          onBlur={onBlur}
        />
        <button
          type="button"
          className="pw-toggle"
          aria-label={t(visible ? 'form.hidePw' : 'form.showPw')}
          aria-pressed={visible}
          onClick={() => setVisible((current) => !current)}
          disabled={disabled}
        >
          {visible ? (
            <FiEyeOff className="ic" aria-hidden="true" />
          ) : (
            <FiEye className="ic" aria-hidden="true" />
          )}
        </button>
      </div>
    </FormField>
  )
}
