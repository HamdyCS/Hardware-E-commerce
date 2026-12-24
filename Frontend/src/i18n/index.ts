import i18n from 'i18next'
import { initReactI18next } from 'react-i18next'
import enAuth from './locales/en/auth.json'
import enCommon from './locales/en/common.json'
import arAuth from './locales/ar/auth.json'
import arCommon from './locales/ar/common.json'

function readInitialLanguage(): 'en' | 'ar' {
  if (typeof window === 'undefined') {
    return 'en'
  }

  try {
    return window.localStorage.getItem('heg-lang') === 'ar' ? 'ar' : 'en'
  } catch {
    return 'en'
  }
}

export function applyDocumentLanguage(language: string): void {
  if (typeof document === 'undefined') {
    return
  }

  const normalized = language === 'ar' ? 'ar' : 'en'
  document.documentElement.lang = normalized
  document.documentElement.dir = normalized === 'ar' ? 'rtl' : 'ltr'
  document.title = normalized === 'ar'
    ? 'HardwareEG — إنشاء حساب وتسجيل دخول'
    : 'HardwareEG — Register & sign in'
}

const initialLanguage = readInitialLanguage()

void i18n.use(initReactI18next).init({
  resources: {
    en: { common: enCommon, auth: enAuth },
    ar: { common: arCommon, auth: arAuth },
  },
  lng: initialLanguage,
  fallbackLng: 'en',
  ns: ['common', 'auth'],
  defaultNS: 'common',
  keySeparator: false,
  nsSeparator: ':',
  interpolation: {
    escapeValue: false,
  },
  react: {
    useSuspense: false,
  },
})

applyDocumentLanguage(initialLanguage)

i18n.on('languageChanged', (language) => {
  applyDocumentLanguage(language)
})

export default i18n
