import { useTranslation } from 'react-i18next'
import { FiAlertTriangle } from 'react-icons/fi'

export interface ErrorSummaryItem {
  field: string
  id: string
  message: string
}

export function ErrorSummary({ items }: { items: ErrorSummaryItem[] }) {
  const { t } = useTranslation('auth')

  if (items.length === 0) {
    return null
  }

  return (
    <div className="error-summary" role="alert">
      <strong>
        <FiAlertTriangle className="ic" aria-hidden="true" />
        {t('err.fixTitle')}
      </strong>
      <ul>
        {items.map((item) => (
          <li key={item.field}>
            <button
              type="button"
              onClick={() => {
                const element = document.getElementById(item.id)
                element?.focus()
              }}
            >
              {item.message}
            </button>
          </li>
        ))}
      </ul>
    </div>
  )
}
