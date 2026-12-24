import { useEffect } from 'react'
import { useSelector } from 'react-redux'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router'
import { FiArrowLeft, FiShield, FiCheck } from 'react-icons/fi'
import { LogoMark } from './icons'
import { ThemeToggle } from './ThemeToggle'
import { LanguageToggle } from './LanguageToggle'
import type { RootState } from '@/store'

function ContextPanel() {
  const { t } = useTranslation('auth')

  return (
    <aside className="context-panel" aria-label={t('ctx.welcomeAria')}>
      <div>
        <h2>{t('ctx.title')}</h2>
        <p className="ctx-lede">{t('ctx.lede')}</p>
      </div>
      <section className="welcome-card">
        <div className="welcome-head">
          <span className="welcome-brand">
            <span className="welcome-mark" aria-hidden="true">
              <svg viewBox="0 0 24 24" aria-hidden="true">
                <path
                  d="M7 4h2.4v6.2h5.2V4H17v16h-2.4v-6.8H9.4V20H7z"
                  fill="currentColor"
                />
              </svg>
            </span>
            <span>
              Hardware<span className="logo-accent">EG</span>
            </span>
          </span>
          <span className="welcome-tag">{t('ctx.welcomeTag')}</span>
        </div>
        <h3 className="welcome-title">{t('ctx.welcomeTitle')}</h3>
        <p className="welcome-text">{t('ctx.welcomeBody')}</p>
      </section>
      <div className="ctx-facts">
        <div className="ctx-fact">
          <FiCheck className="ic" aria-hidden="true" />
          <span>{t('ctx.factPrice')}</span>
        </div>
        <div className="ctx-fact">
          <FiCheck className="ic" aria-hidden="true" />
          <span>{t('ctx.factStock')}</span>
        </div>
        <div className="ctx-fact">
          <FiCheck className="ic" aria-hidden="true" />
          <span>{t('ctx.factReturns')}</span>
        </div>
        <div className="ctx-fact">
          <FiShield className="ic" aria-hidden="true" />
          <span>{t('ctx.factPay')}</span>
        </div>
      </div>
      <p className="ctx-foot">{t('ctx.foot')}</p>
    </aside>
  )
}

export function AuthLayout({ children }: { children: React.ReactNode }) {
  const { t: tc } = useTranslation('common')
  const language = useSelector((state: RootState) => state.ui.language)
  const theme = useSelector((state: RootState) => state.ui.theme)

  useEffect(() => {
    document.documentElement.lang = language
    document.documentElement.dir = language === 'ar' ? 'rtl' : 'ltr'
  }, [language])

  useEffect(() => {
    document.documentElement.setAttribute('data-theme', theme)
  }, [theme])

  return (
    <div className="auth-app">
      <a className="skip-link" href="#app">
        {tc('skip')}
      </a>

      <div className="topbar">
        <div className="topbar-in">
          <span className="topbar-msg">
            <FiShield className="ic" aria-hidden="true" />
            <span>{tc('announce')}</span>
          </span>
          <LanguageToggle />
        </div>
      </div>

      <header className="site-header">
        <div className="nav-row">
          <Link className="logo" to="/" aria-label={tc('logo.aria')}>
            <LogoMark />
            <span>
              Hardware<span className="logo-accent">EG</span>
            </span>
          </Link>
          <span className="header-spacer" />
          <Link className="back-link" to="/" aria-label={tc('nav.back')}>
            <FiArrowLeft className="ic dir-ic" aria-hidden="true" />
            <span>{tc('nav.back')}</span>
          </Link>
          <ThemeToggle />
        </div>
      </header>

      <main className="auth-main" id="app" tabIndex={-1}>
        <div className="auth-wrap">
          <div className="auth-grid">
            <section className="auth-card" aria-labelledby="screenTitle">
              {children}
            </section>
            <ContextPanel />
          </div>
        </div>
      </main>

      <footer className="site-footer">
        <div className="footer-in">
          <span>{tc('footer.note')}</span>
          <span className="foot-links">
            <b>{tc('footer.brand')}</b>
            <span>{tc('footer.version')}</span>
          </span>
        </div>
      </footer>

    </div>
  )
}
