import { createSlice, type PayloadAction } from '@reduxjs/toolkit'

export type Language = 'en' | 'ar'
export type Theme = 'light' | 'dark'

export interface UiState {
  language: Language
  theme: Theme
}

function readStoredLanguage(): Language {
  if (typeof window === 'undefined') {
    return 'en'
  }

  try {
    return window.localStorage.getItem('heg-lang') === 'ar' ? 'ar' : 'en'
  } catch {
    return 'en'
  }
}

function readInitialTheme(): Theme {
  if (typeof window === 'undefined') {
    return 'light'
  }

  try {
    const stored = window.localStorage.getItem('heg-theme')
    if (stored === 'dark' || stored === 'light') {
      return stored
    }
  } catch {
    // Ignore storage access errors.
  }

  return document.documentElement.getAttribute('data-theme') === 'dark' ? 'dark' : 'light'
}

const initialState: UiState = {
  language: readStoredLanguage(),
  theme: readInitialTheme(),
}

const uiSlice = createSlice({
  name: 'ui',
  initialState,
  reducers: {
    setLanguage(state, action: PayloadAction<Language>) {
      state.language = action.payload
    },
    setTheme(state, action: PayloadAction<Theme>) {
      state.theme = action.payload
    },
  },
})

export const { setLanguage, setTheme } = uiSlice.actions

export default uiSlice.reducer
