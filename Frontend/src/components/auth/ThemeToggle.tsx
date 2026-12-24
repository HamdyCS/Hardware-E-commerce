import { useTranslation } from 'react-i18next'
import { useDispatch, useSelector } from 'react-redux'
import { FiMoon, FiSun } from 'react-icons/fi'
import type { AppDispatch, RootState } from '@/store'
import { setTheme } from '@/store/slices/uiSlice'

function updateThemeChrome(theme: 'light' | 'dark') {
  document.documentElement.setAttribute('data-theme', theme)
  try {
    window.localStorage.setItem('heg-theme', theme)
  } catch {
    // Ignore storage access errors.
  }
  const meta = document.querySelector('meta[name="theme-color"]')
  if (meta) {
    meta.setAttribute('content', theme === 'dark' ? '#0e0c0b' : '#171512')
  }
}

export function ThemeToggle() {
  const { t } = useTranslation('common')
  const dispatch = useDispatch<AppDispatch>()
  const theme = useSelector((state: RootState) => state.ui.theme)
  const isDark = theme === 'dark'

  const toggleTheme = () => {
    const next = isDark ? 'light' : 'dark'
    updateThemeChrome(next)
    dispatch(setTheme(next))
  }

  return (
    <button
      className="theme-btn"
      id="themeBtn"
      type="button"
      aria-label={t(isDark ? 'theme.toLight' : 'theme.toDark')}
      title={t(isDark ? 'theme.toLight' : 'theme.toDark')}
      onClick={toggleTheme}
    >
      <span className="theme-ic-wrap" aria-hidden="true">
        <FiMoon className="ic theme-ic theme-ic-moon" />
        <FiSun className="ic theme-ic theme-ic-sun" />
      </span>
      <span className="theme-label">{t(isDark ? 'theme.light' : 'theme.dark')}</span>
    </button>
  )
}
