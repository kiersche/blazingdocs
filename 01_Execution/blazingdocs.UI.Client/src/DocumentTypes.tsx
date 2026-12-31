import { useEffect, useRef, useState } from 'react'
import { Copy, Eye, FilePlus2, FileText, LockKeyhole, Plus, SlidersHorizontal, Trash2 } from 'lucide-react'
import { api, treeOrder, type FieldDefinition, type Kind } from './api'
import { ConfirmDelete } from './ConfirmDelete'
import { MetadataFields } from './MetadataFields'
import { TypeFields } from './TypeFields'
import { canMove, draftRequest, effectiveFields, readDraft, type Draft } from './typeDraft'
import './documentTypes.css'

export function DocumentTypes({guard}: {guard: {current: boolean}}) {
  const [types, setTypes] = useState<Kind[]>([])
  const [catalog, setCatalog] = useState<FieldDefinition[]>([])
  const [original, setOriginal] = useState<Draft>()
  const [draft, setDraft] = useState<Draft>()
  const [preview, setPreview] = useState(false)
  const [samples, setSamples] = useState<Record<number, string>>({})
  const [deleting, setDeleting] = useState(false)
  const [busy, setBusy] = useState(true)
  const [error, setError] = useState('')
  const [failed, setFailed] = useState(false)
  const selectedKind = useRef<HTMLButtonElement>(null)
  const nameInput = useRef<HTMLInputElement>(null)
  const dirty = !!draft && JSON.stringify(original) !== JSON.stringify(draft)
  const current = types.find(type => type.id === draft?.id)
  const parent = types.find(type => type.id === draft?.parentId)
  const locked = current?.parentId === null

  useEffect(() => {
    guard.current = dirty
    if (!dirty) return
    const warn = (event: BeforeUnloadEvent) => event.preventDefault()
    window.addEventListener('beforeunload', warn)
    return () => window.removeEventListener('beforeunload', warn)
  }, [dirty, guard])

  useEffect(() => {
    if (!busy) selectedKind.current?.scrollIntoView({block: 'nearest'})
  }, [busy, draft?.id])

  function show(next: Draft) {
    setDraft(next)
    setPreview(false)
    setSamples({})
    setError('')
  }

  async function load(id?: number, refresh = true) {
    setBusy(true)
    setError('')
    setFailed(false)
    try {
      const [all, definitions] = refresh ? await Promise.all([
        api<Kind[]>('/document-types'), api<FieldDefinition[]>('/property-fields')
      ]) : [types, catalog]
      const ordered = refresh ? treeOrder(all) : all
      const next = await readDraft(ordered.find(type => type.id === id) ?? ordered[0], definitions)
      setTypes(ordered)
      setCatalog(definitions)
      setOriginal(next)
      show(next)
    } catch {
      setDraft(undefined)
      setFailed(true)
      setError('Dokumentarten konnten nicht vollständig geladen werden.')
    } finally { setBusy(false) }
  }
  useEffect(() => { void load() }, [])

  function discard() {
    return !dirty || confirm('Ungespeicherte Änderungen an der Dokumentart verwerfen?')
  }

  function changeParent(parentId: number) {
    const next = types.find(type => type.id === parentId)
    if (!draft || !next) return
    const entries = Object.entries(draft.overrides)
    const retained = entries.filter(([id]) => next.fields.some(field => field.id === Number(id)))
    if (retained.length !== entries.length && !confirm('Anpassungen an entfallenden Feldern verwerfen?')) return
    setDraft({...draft, parentId, overrides: Object.fromEntries(retained)})
  }

  function start(copy: boolean) {
    if (!draft || !discard()) return
    show(copy ? {...draft, id: undefined, name: draft.name + ' (Kopie)'} :
      {name: '', parentId: original?.id ?? types[0].id, direct: [], overrides: {}})
    requestAnimationFrame(() => { nameInput.current?.focus(); nameInput.current?.select() })
  }

  async function save() {
    if (!draft || busy) return
    setBusy(true)
    setError('')
    try {
      const saved = await api<{id: number}>(draft.id ? '/document-types/' + draft.id : '/document-types', {
        method: draft.id ? 'PUT' : 'POST', headers: {'Content-Type': 'application/json'},
        body: JSON.stringify(draftRequest(draft))
      })
      setDraft(undefined)
      await load(saved.id)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Speichern fehlgeschlagen.')
      setBusy(false)
    }
  }

  const fields = draft ? effectiveFields(draft, parent) : []
  const parents = types.filter(type => canMove(current, type, types) &&
    !draft?.direct.some(field => type.fields.some(candidate => candidate.id === field.id)))
  const hasChildren = types.some(type => type.parentId === draft?.id)
  return <section className="overview type-manager">
    <div className="heading">
      <h1>Dokumentarten</h1>
      <button className="primary" disabled={busy || failed} onClick={() => start(false)}><Plus/>Neue Dokumentart</button>
    </div>
    {failed ? <><p role="alert">{error}</p><button onClick={() => void load()}>Erneut versuchen</button></> :
      !draft ? <p role="status">Dokumentarten werden geladen …</p> :
      <div className="type-layout">
        <div className="list type-tree" aria-label="Dokumentarten">
          {types.map(kind => <button key={kind.id} ref={kind.id === draft.id ? selectedKind : undefined} disabled={busy} aria-pressed={kind.id === draft.id}
            style={{paddingLeft: 10 + Math.min(kind.ancestors.length, 7) * 14}}
            onClick={() => { if (kind.id !== draft.id && discard()) void load(kind.id, false) }}>
            {kind.parentId === null ? <LockKeyhole/> : <FileText/>}{kind.name}
          </button>)}
          {!draft.id && <button ref={selectedKind} aria-pressed="true" disabled><FilePlus2/>{draft.name || 'Neue Dokumentart'}</button>}
        </div>
        <fieldset className="list type-form" disabled={busy}>
          <div className="actions">
            <h2>{current?.name ?? 'Neue Dokumentart'}</h2>
            {current && !locked && <button disabled={dirty} onClick={() => start(true)}><Copy/>Duplizieren</button>}
          </div>
          <div className="type-tabs">
            <button aria-pressed={!preview} onClick={() => setPreview(false)}><SlidersHorizontal/>Konfiguration</button>
            <button aria-pressed={preview} onClick={() => setPreview(true)}><Eye/>Formularvorschau</button>
          </div>
          {preview ? <>
            <p>Testeingaben in der Vorschau werden nicht gespeichert.</p>
            <MetadataFields editing fields={fields} values={samples} onChange={setSamples}/>
          </> : <>
            {locked ? <p>Die Basisart und ihre Felder sind geschützt. Alle Unterarten erben diese Felder.</p> :
              <div className="type-inputs">
                <label>Name<input ref={nameInput} value={draft.name} placeholder="z. B. Werkstattrechnung"
                  onChange={e => setDraft({...draft, name: e.target.value})}/></label>
                <label>Übergeordnete Dokumentart
                  <select value={draft.parentId!} onChange={e => changeParent(Number(e.target.value))}>
                    {parents.map(type => <option key={type.id} value={type.id}>{'　'.repeat(type.ancestors.length)}{type.name}</option>)}
                  </select>
                </label>
              </div>}
            {!locked && <p className="type-hint">Zur Auswahl stehen nur Arten, bei denen keine Felder entfallen oder doppelt vorkommen.</p>}
            <TypeFields key={draft.id ?? 'new'} draft={draft} fields={fields} catalog={catalog} types={types}
              locked={locked} update={next => {
                setDraft(next)
                if (next.direct.length < draft.direct.length) setSamples({})
              }}/>
          </>}
          {error && <p role="alert">{error}</p>}
          {!locked && <div className="type-buttons actions">
            {current && <button className="type-remove" disabled={dirty || hasChildren}
              onClick={() => setDeleting(true)}><Trash2/>Löschen</button>}
            <button disabled={!dirty} onClick={() => { if (original) show(original) }}>Abbrechen</button>
            <button className="primary" disabled={!dirty || !draft.name.trim()} onClick={save}>Speichern</button>
          </div>}
          {hasChildren && !locked && <p className="type-hint">Dokumentarten mit Unterarten können nicht gelöscht werden.</p>}
        </fieldset>
      </div>}
    {deleting && current && <ConfirmDelete title="Dokumentart löschen?" cancel={() => setDeleting(false)}
      remove={async () => {
        await api<void>('/document-types/' + current.id, {method: 'DELETE'})
        setDeleting(false)
        await load(current.parentId ?? undefined)
      }}>
      <p>„{current.name}“ samt Feldzuordnungen und Anpassungen löschen? Die Felder bleiben im Katalog.</p>
    </ConfirmDelete>}
  </section>
}
