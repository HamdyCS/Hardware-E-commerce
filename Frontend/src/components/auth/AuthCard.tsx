import * as React from 'react'
import { cn } from '@/lib/utils'

export interface AuthCardProps {
  title: string
  lede?: string
  steps?: React.ReactNode
  children: React.ReactNode
  className?: string
}

export function AuthCard({ title, lede, steps, children, className }: AuthCardProps) {
  return (
    <>
      <div className="auth-card-head">
        {steps}
        <h1 id="screenTitle" tabIndex={-1}>
          {title}
        </h1>
        {lede ? <p className="lede">{lede}</p> : null}
      </div>
      <div className={cn('min-w-0', className)}>{children}</div>
    </>
  )
}
