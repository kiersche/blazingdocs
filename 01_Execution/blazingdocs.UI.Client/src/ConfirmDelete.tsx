import { useEffect, useRef, useState, type ReactNode } from 'react'

export function ConfirmDelete({title, children, cancel, remove}: {
  title: string, children: ReactNode, cancel: () => void, remove: () => Promise<void>
}) {
  const dialog = useRef<HTMLDialogElement>(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  useEffect(() => {
    const element = dialog.current!
    element.showModal()
    return () => element.close()
  }, [])
  return <dialog aria-labelledby="delete-title" ref={dialog} onCancel={e => busy ? e.preventDefault() : cancel()}>
    <h2 id="delete-title">{title}</h2>
    {children}
    {error && <p role="alert">{error}</p>}
    <div className="actions">
      <button disabled={busy} onClick={cancel}>Abbrechen</button>
      <button className="danger" disabled={busy} onClick={async () => {
        setBusy(true)
        try { await remove() }
        catch (e) {
          setError(e instanceof Error ? e.message : 'Löschen fehlgeschlagen.')
          setBusy(false)
        }
      }}>Löschen</button>
    </div>
  </dialog>
}
