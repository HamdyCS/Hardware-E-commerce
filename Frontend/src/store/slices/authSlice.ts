import { createSlice, type PayloadAction } from '@reduxjs/toolkit'
import type { AuthNotice, AuthUser } from '@/types/auth'

export type SessionStatus = 'loading' | 'authenticated' | 'signed-out'

export interface AuthState {
  user: AuthUser | null
  status: SessionStatus
  returnUrl: string | null
  notice: AuthNotice
}

const initialState: AuthState = {
  user: null,
  status: 'loading',
  returnUrl: null,
  notice: null,
}

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    sessionLoading(state) {
      if (state.status !== 'authenticated') {
        state.status = 'loading'
      }
    },
    signedIn(state, action: PayloadAction<AuthUser>) {
      state.user = action.payload
      state.status = 'authenticated'
      state.notice = null
    },
    signedOut(
      state,
      action: PayloadAction<{ notice?: AuthNotice } | undefined>,
    ) {
      state.user = null
      state.status = 'signed-out'
      if (action.payload && 'notice' in action.payload) {
        state.notice = action.payload.notice ?? null
      }
    },
    setReturnUrl(state, action: PayloadAction<string | null>) {
      state.returnUrl = action.payload
    },
    setNotice(state, action: PayloadAction<AuthNotice>) {
      state.notice = action.payload
    },
    clearNotice(state) {
      state.notice = null
    },
  },
})

export const {
  sessionLoading,
  signedIn,
  signedOut,
  setReturnUrl,
  setNotice,
  clearNotice,
} = authSlice.actions

export default authSlice.reducer
