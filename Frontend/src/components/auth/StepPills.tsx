import { useTranslation } from 'react-i18next'
import { FiCheck } from 'react-icons/fi'

export function StepPills({
  active,
  second = 'emailCode',
}: {
  active: 1 | 2
  second?: 'emailCode' | 'resetCode'
}) {
  const { t } = useTranslation('auth')

  return (
    <div
      className="step-row"
      aria-label={t(active === 1 ? 'step.oneOfTwo' : 'step.twoOfTwo')}
    >
      <span className={`step-pill ${active === 1 ? 'on' : 'done'}`}>
        {active === 1 ? null : <FiCheck aria-hidden="true" />}
        {t('step.password')}
      </span>
      <span className="step-arrow" aria-hidden="true">
        &rarr;
      </span>
      <span className={`step-pill ${active === 2 ? 'on' : ''}`}>
        {t(second === 'resetCode' ? 'step.resetCode' : 'step.emailCode')}
      </span>
    </div>
  )
}
