import * as React from 'react'

export interface ResultPanelProps {
  icon: React.ReactNode
  iconTone?: 'default' | 'ok' | 'warn'
  title: string
  body: string
  children?: React.ReactNode
}

export function ResultPanel({
  icon,
  iconTone = 'default',
  title,
  body,
  children,
}: ResultPanelProps) {
  const toneClass =
    iconTone === 'ok' ? ' ok' : iconTone === 'warn' ? ' warn' : ''

  return (
    <div className="result-panel">
      <div className={`gate-icon${toneClass}`} aria-hidden="true">
        {icon}
      </div>
      <h1 className="gate-title" id="screenTitle" tabIndex={-1}>
        {title}
      </h1>
      <p className="gate-body">{body}</p>
      {children}
    </div>
  )
}
