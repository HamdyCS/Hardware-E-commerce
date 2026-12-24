import { useTranslation } from 'react-i18next'
import { useDispatch, useSelector } from 'react-redux'
import { FiGlobe } from 'react-icons/fi'
import type { AppDispatch, RootState } from '@/store'
import { setLanguage } from '@/store/slices/uiSlice'
import i18n from '@/i18n'

export function LanguageToggle() {
  const { t } = useTranslation('common')
  const dispatch = useDispatch<AppDispatch>()
  const language = useSelector((state: RootState) => state.ui.language)
  const nextLanguage = language === 'en' ? 'ar' : 'en'

  const switchLanguage = () => {
    try {
      window.localStorage.setItem('heg-lang', nextLanguage)
    } catch {
      // Ignore storage access errors.
    }
    dispatch(setLanguage(nextLanguage))
    void i18n.changeLanguage(nextLanguage)
  }

  return (
    <button
      className="lang-btn"
      id="langBtn"
      type="button"
      aria-label={t('lang.switch')}
      onClick={switchLanguage}
    >
      <FiGlobe className="ic" aria-hidden="true" />
      <span>{language === 'en' ? 'العربية' : 'English'}</span>
    </button>
  )
}
