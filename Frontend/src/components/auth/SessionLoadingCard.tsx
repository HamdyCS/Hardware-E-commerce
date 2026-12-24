import { useTranslation } from 'react-i18next'
import { AuthLayout } from './AuthLayout'
import { AuthCard } from './AuthCard'
import { Skeleton } from '@/components/ui/skeleton'

export function SessionLoadingCard() {
  const { t } = useTranslation('auth')

  return (
    <AuthLayout>
      <AuthCard title={t('ac.loadingTitle')} lede={t('ac.loadingBody')}>
        <div className="skeleton" aria-hidden="true">
          <div style={{ display: 'flex', alignItems: 'center', gap: 14 }}>
            <Skeleton className="h52" />
            <div style={{ flex: 1 }}>
              <Skeleton className="h20 w60" style={{ marginBottom: 8 }} />
              <Skeleton className="w40" />
            </div>
          </div>
          <Skeleton className="h96" style={{ marginTop: 8 }} />
          <Skeleton className="w75" />
          <Skeleton className="w60" />
          <Skeleton className="w40" />
        </div>
        <p className="sr-only" role="status">
          {t('ac.loadingTitle')}
        </p>
      </AuthCard>
    </AuthLayout>
  )
}
