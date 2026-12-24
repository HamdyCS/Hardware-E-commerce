export function errorCopyKeys(code: string): { titleKey: string; bodyKey: string } {
  const safe = /^[a-z_]+$/.test(code) ? code : 'unexpected_error'
  return {
    titleKey: `error.${safe}.title`,
    bodyKey: `error.${safe}.body`,
  }
}
