import * as React from 'react'
import {
  FiAlertTriangle,
  FiCheckCircle,
  FiClock,
  FiInfo,
  FiLock,
} from 'react-icons/fi'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'

export type AuthAlertVariant = 'danger' | 'warn' | 'info' | 'success'

export interface AuthAlertProps {
  variant: AuthAlertVariant
  title: string
  body?: React.ReactNode
  icon?: React.ReactNode
  actions?: React.ReactNode
}

export function AuthAlertIcon({ name }: { name: 'clock' | 'lock' | 'alert' | 'info' }) {
  switch (name) {
    case 'clock':
      return <FiClock className="ic" aria-hidden="true" />
    case 'lock':
      return <FiLock className="ic" aria-hidden="true" />
    case 'alert':
      return <FiAlertTriangle className="ic" aria-hidden="true" />
    default:
      return <FiInfo className="ic" aria-hidden="true" />
  }
}

function defaultIcon(variant: AuthAlertVariant): React.ReactNode {
  switch (variant) {
    case 'success':
      return <FiCheckCircle className="ic" aria-hidden="true" />
    case 'warn':
      return <FiClock className="ic" aria-hidden="true" />
    case 'danger':
      return <FiAlertTriangle className="ic" aria-hidden="true" />
    default:
      return <FiInfo className="ic" aria-hidden="true" />
  }
}

export function AuthAlert({
  variant,
  title,
  body,
  icon,
  actions,
}: AuthAlertProps) {
  const alertVariant =
    variant === 'warn' ? 'warning' : variant

  return (
    <Alert variant={alertVariant}>
      {icon ?? defaultIcon(variant)}
      <AlertDescription>
        <AlertTitle>{title}</AlertTitle>
        {body ? <span>{body}</span> : null}
        {actions ? <div className="notice-actions">{actions}</div> : null}
      </AlertDescription>
    </Alert>
  )
}
