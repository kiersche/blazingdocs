import { useEffect, useState } from 'react'
import { ArrowLeft, Check, ChevronRight, PanelRight, Pencil, RotateCcw } from 'lucide-react'
import { api, suggestion, type Edit, type Item, type Kind } from './api'
import { MetadataFields } from './MetadataFields'
import { Viewer } from './Viewer'
import { DocumentCategories } from './DocumentCategories'
import { PaperLocation, type PaperDraft, validPosition } from './PaperLocation'

type Draft = Omit<Edit, 'paper'> & {paper: PaperDraft | null}

function toDraft(edit: Edit): Draft {
  const paper = edit.paper
  return {...edit, paper: paper ? {containerId: paper.containerId, position: paper.index?.toString() ?? ''} : null}
}

type Props = {
  item: Item, types: Kind[], hasNext: boolean, close: () => void,
  saved: (next: boolean, updated: Edit) => void
}

export default function Editor({item, types, close, hasNext, saved}: Props) {
  const [draft, setDraft] = useState<Draft>()
  const [original, setOriginal] = useState<Draft>()
  const [proposal, suggest] = useState(suggestion(item))
  const [editing, setEditing] = useState(!item.reviewedAt)
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const [hidden, setHidden] = useState(false)
  const [size, setSize] = useState(() => Number(localStorage.getItem('editorWidth')) || (editing ? 40 : 28))
  const dirty = JSON.stringify(draft) !== JSON.stringify(original)
  const invalidPosition = !!draft?.paper && !validPosition(draft.paper.position)
  const path = '/documents/' + item.id

  useEffect(() => {
    api<Edit>(path).then(toDraft).then(value => { setDraft(value); setOriginal(value) }).catch(e => setError(e.message))
  }, [path])
  useEffect(() => {
    if (!dirty) return
    const warn = (e: BeforeUnloadEvent) => e.preventDefault()
    window.addEventListener('beforeunload', warn)
    return () => window.removeEventListener('beforeunload', warn)
  }, [dirty])

  const kind = types.find(t => t.id === draft?.typeId)
  const recommended = kind?.fields.filter(f => f.isRecommended) ?? []
  const missing = recommended.filter(f => !draft?.values[f.id]?.trim())
  function resize(value: number) {
    const width = Math.min(65, Math.max(25, value))
    setSize(width)
    localStorage.setItem('editorWidth', String(width))
  }
  async function save(action: 'metadata' | 'review' | 'revoke-review' | 'update-metadata-and-review') {
    if (!draft || invalidPosition) return
    const { modified, typeId, values, categoryIds } = draft
    const paper = draft.paper === original?.paper ? undefined : draft.paper
      ? {containerId: draft.paper.containerId, index: draft.paper.position ? Number(draft.paper.position) : null}
      : {containerId: null}
    const metadata = action === 'metadata' || action === 'update-metadata-and-review'
    setBusy(true)
    setError('')
    try {
      const updated = await api<Edit>(path + '/' + action, {
        method: action === 'metadata' ? 'PUT' : 'POST', headers: {'Content-Type': 'application/json'},
        body: JSON.stringify(metadata ? {modified, typeId, values, categoryIds, paper} : {modified})
      })
      const savedDraft = toDraft(updated)
      setOriginal(savedDraft)
      setDraft(savedDraft)
      setEditing(false)
      saved(action === 'review' || action === 'update-metadata-and-review', updated)
    } catch (e) { setError(String(e)) }
    finally { setBusy(false) }
  }

  return <main className="editor">
    <header>
      <button disabled={busy} onClick={() => { if (!dirty || confirm('Ungespeicherte Änderungen verwerfen?')) close() }}>
        <ArrowLeft/> Übersicht</button>
      <strong>{item.filename}</strong>
      <button onClick={() => setHidden(!hidden)} aria-pressed={!hidden}><PanelRight/>{hidden ? 'Details' : 'Datei'}</button>
    </header>
    <div className={'split' + (hidden ? ' reading' : '')} style={{gridTemplateColumns: hidden ? '1fr' : 'minmax(0, 1fr) 12px max(330px, ' + size + '%)'}}>
      <Viewer item={item} suggest={suggest}/>
      {!hidden && <>
        <div className="divider" role="separator" aria-label="Breite der Details" aria-orientation="vertical"
          tabIndex={0} aria-valuenow={size} aria-valuemin={25} aria-valuemax={65}
          onKeyDown={e => { if (e.key === 'ArrowLeft' || e.key === 'ArrowRight') resize(size + (e.key === 'ArrowLeft' ? 2 : -2)) }}
          onPointerDown={e => e.currentTarget.setPointerCapture(e.pointerId)}
          onPointerMove={e => {
            if (!e.currentTarget.hasPointerCapture(e.pointerId)) return
            const box = e.currentTarget.parentElement!.getBoundingClientRect()
            resize(Math.round(100 * (box.right - e.clientX) / box.width))
          }}/>
        <aside className="details">
          <div className="formScroll">
            <h2>{editing ? 'Metadaten erfassen' : 'Dokumentdetails'}</h2>
            {draft && kind && <fieldset disabled={busy}>
              <label>Dokumentart
                {editing ? <select value={kind.id} onChange={event => {
                  const target = types.find(t => t.id === Number(event.target.value))!
                  const allowed = new Set(target.fields.map(f => f.id))
                  if ([...Object.entries(draft.values), ...Object.entries(original?.values ?? {})]
                    .some(([id, value]) => value.trim() && !allowed.has(+id))) {
                    setError('Bitte zuerst die Angaben entfernen und speichern, die bei der neuen Dokumentart entfallen.')
                    return
                  }
                  setError('')
                  setDraft({...draft, typeId: target.id, values: Object.fromEntries(
                    Object.entries(draft.values).filter(([id]) => allowed.has(+id)))})
                }}>
                  {types.map(t => <option key={t.id} value={t.id}>{'　'.repeat(t.ancestors.length)}{t.name}</option>)}
                </select> : <strong>{kind.name}</strong>}
              </label>
              <DocumentCategories editing={editing} ids={draft.categoryIds}
                change={categoryIds => setDraft({...draft, categoryIds})}/>
              <PaperLocation editing={editing} paper={draft.paper} change={paper => setDraft({...draft, paper})}/>
              <MetadataFields fields={kind.fields} values={draft.values} editing={editing} proposal={proposal}
                onChange={values => setDraft({...draft, values})}/>
            </fieldset>}
          </div>
          <footer>
            {error && <p role="alert">{error}</p>}
            {draft && <>
              {editing && recommended.length > 0 && <p>{recommended.length - missing.length} von {recommended.length} empfohlenen Feldern ausgefüllt</p>}
              <div className="actions">
                {editing ? <>
                  <button disabled={busy} onClick={() => {
                    setDraft(original)
                    setError('')
                    setEditing(false)
                  }}>Abbrechen</button>
                  <button disabled={busy || invalidPosition} onClick={() => save('metadata')}>Speichern</button>
                </> :
                  <button disabled={busy} onClick={() => { setEditing(true); if (!localStorage.getItem('editorWidth')) setSize(40) }}><Pencil/>Bearbeiten</button>}
                {draft.reviewed ? !editing && <button disabled={busy} onClick={() => save('revoke-review')}><RotateCcw/>Zurück in den Posteingang</button> :
                  <button className="primary" disabled={busy || invalidPosition} onClick={() => save(dirty ? 'update-metadata-and-review' : 'review')}><Check/>{hasNext ? 'Fertig & weiter' : 'Fertig'}{hasNext && <ChevronRight/>}</button>}
              </div>
            </>}
          </footer>
        </aside>
      </>}
    </div>
  </main>
}
