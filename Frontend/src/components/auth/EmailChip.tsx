import { FiMail } from 'react-icons/fi'

export function EmailChip({ label, email }: { label: string; email: string }) {
  return (
    <div className="field" style={{ marginBottom: 16 }}>
      <span className="hint">{label}</span>
      <div className="email-chip">
        <FiMail className="ic" aria-hidden="true" />
        <span className="num" style={{ direction: 'ltr', unicodeBidi: 'isolate' }}>
          {email}
        </span>
      </div>
    </div>
  )
}
