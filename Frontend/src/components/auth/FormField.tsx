import * as React from 'react'
import { FiAlertTriangle } from 'react-icons/fi'
import { cn } from '@/lib/utils'

export interface FormFieldProps {
  id: string
  label: string
  error?: string
  hint?: string
  children: React.ReactNode
  className?: string
}

export function FormField({ id, label, error, hint, children, className }: FormFieldProps) {
  return (
    <div className={cn('field', className)}>
      <label htmlFor={id}>{label}</label>
      {children}
      {hint ? (
        <span className="hint" id={`${id}-hint`}>
          {hint}
        </span>
      ) : null}
      {error ? (
        <span className="field-err" id={`${id}-err`} role="alert">
          <FiAlertTriangle className="ic" aria-hidden="true" />
          <span>{error}</span>
        </span>
      ) : null}
    </div>
  )
}
