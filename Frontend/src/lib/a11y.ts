export function describedBy(
  id: string,
  options: { hint?: boolean; error?: boolean },
): string | undefined {
  const ids: string[] = []
  if (options.hint) {
    ids.push(`${id}-hint`)
  }
  if (options.error) {
    ids.push(`${id}-err`)
  }
  return ids.length > 0 ? ids.join(' ') : undefined
}

export function hasControlCharacters(value: string): boolean {
  for (let index = 0; index < value.length; index += 1) {
    const code = value.charCodeAt(index)
    if (code <= 0x1f || code === 0x7f) {
      return true
    }
  }
  return false
}
