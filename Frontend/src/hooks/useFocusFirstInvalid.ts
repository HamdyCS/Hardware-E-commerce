import { useEffect, useRef } from 'react'

export function useFocusFirstInvalid(attempt: number, errorsKey: string) {
  const focusedAttempt = useRef(0)

  useEffect(() => {
    if (attempt <= 0 || errorsKey.length === 0 || focusedAttempt.current === attempt) {
      return
    }

    focusedAttempt.current = attempt
    const frame = window.requestAnimationFrame(() => {
      const firstInvalid = document.querySelector<HTMLElement>(
        '#app [aria-invalid="true"]',
      )
      firstInvalid?.focus()
    })

    return () => window.cancelAnimationFrame(frame)
  }, [attempt, errorsKey])
}
