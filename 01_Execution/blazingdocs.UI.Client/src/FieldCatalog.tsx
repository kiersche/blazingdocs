import { useEffect, useRef, useState, type FormEvent } from 'react'
import { ChevronDown, LockKeyhole, Pencil, Plus, Search, Trash2 } from 'lucide-react'
import { fieldTypes } from './fieldTypes'
import { api, type Field, type FieldDefinition, type Kind } from './api'

import { ConfirmDelete } from './ConfirmDelete'

type Usage = {kind: Kind, field: Field}
type Change = {action: 'create'} | {action: 'rename' | 'delete', field: FieldDefinition}

function collectUsages(kinds: Kind[]) {
  const usages = new Map<number, Usage[]>()
  for (const kind of kinds) {
    for (const field of kind.fields) {
      const entries = usages.get(field.id) ?? []
      entries.push({kind, field})
      usages.set(field.id, entries)
    }
  }
  return usages
}

export function FieldCatalog() {
  const [cleanup, setCleanup] = useState<FieldDefinition[]>()
  const [fields, setFields] = useState<FieldDefinition[]>([])
  const [kinds, setKinds] = useState<Kind[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(false)
  const [query, setQuery] = useState('')
  const [expanded, setExpanded] = useState<number>()
  const [change, setChange] = useState<Change>()
  const selectedRow = useRef<HTMLButtonElement>(null)

  async function load() {
    setLoading(true)
    setError(false)
    try {
      const [definitions, types] = await Promise.all([
        api<FieldDefinition[]>('/property-fields'), api<Kind[]>('/document-types')
      ])
      setFields(definitions.sort((a, b) => a.name.localeCompare(b.name, 'de', {numeric: true})))
      setKinds(types)
    } catch { setError(true) }
    finally { setLoading(false) }
  }
  useEffect(() => { void load() }, [])
  useEffect(() => {
    if (!loading) selectedRow.current?.focus()
  }, [loading])

  const usages = collectUsages(kinds)
  const unused = fields.filter(field => !usages.has(field.id))
  const filter = query.trim().toLowerCase()
  const visible = fields.filter(field =>
    field.name.toLowerCase().includes(filter) || fieldTypes[field.type].label.toLowerCase().includes(filter) ||
    usages.get(field.id)?.some(use => [use.kind.name, use.field.name].some(name => name.toLowerCase().includes(filter))))

  return <section className="overview field-catalog">
    <div className="heading">
      <h1>Felder {!loading && !error && <span>{visible.length}</span>}</h1>
      <div className="actions">
        <button disabled={loading || error || !unused.length} onClick={() => setCleanup(unused)}>
          <Trash2/>Unbenutzte löschen ({unused.length})</button>
        <button className="primary" disabled={loading || error} onClick={() => setChange({action: 'create'})}>
          <Plus/>Neues Feld</button>
      </div>
    </div>
    {loading ? <p role="status">Felder werden geladen …</p> :
      error ? <><p role="alert">Felder und Dokumentarten konnten nicht geladen werden.</p>
        <button onClick={load}>Erneut versuchen</button></> :
      <div className="list">
        <div className="search"><Search/><input type="search" aria-label="Felder suchen"
          placeholder="Feld, Typ oder Dokumentart" value={query} onChange={e => setQuery(e.target.value)}/></div>
        {!visible.length ? <div className="category-row">
          <p role="status">{filter ? 'Keine Treffer' : 'Noch keine Felder vorhanden'}</p>
          {filter && <button onClick={() => setQuery('')}>Suche zurücksetzen</button>}
        </div> : <div className="field-grid labels"><span>Feldname</span><span>Datentyp</span><span>Verwendet in</span></div>}
        {visible.map(definition => {
          const uses = usages.get(definition.id) ?? []
          const locked = uses.some(use => !use.kind.ancestors.length)
          const open = expanded === definition.id
          const {icon: Icon, label} = fieldTypes[definition.type]
          return <div key={definition.id}>
            <button ref={open ? selectedRow : undefined} className="field-grid" aria-expanded={open} aria-controls={'usage-' + definition.id}
              onClick={() => setExpanded(open ? undefined : definition.id)}>
              <span className="field-name"><b><Icon/></b>{definition.name}
                {locked && <LockKeyhole aria-label="Geschütztes Basisfeld"/>}</span>
              <span>{label}</span>
              <span className={uses.length ? 'used' : ''}>{!uses.length ? 'Unbenutzt' :
                uses.length === 1 ? uses[0].kind.name : uses.length + ' Dokumentarten'}</span>
              <ChevronDown/>
            </button>
            <div className="field-details" hidden={!open} id={'usage-' + definition.id}>
              {open && <>
                {uses.length ? <ul aria-label="Verwendung nach Dokumentart">
                  {uses.map(({kind, field}) => <li key={kind.id}>
                    <div><strong>{kind.name}</strong>
                      {field.name !== definition.name && <span>Als „{field.name}“</span>}</div>
                    <span>{field.isInherited
                      ? 'Geerbt von ' + kinds.find(type => type.id === field.sourceDocumentTypeId)?.name
                      : 'Direkt zugeordnet'}{field.hasOverride && ' · angepasst'}</span>
                  </li>)}
                </ul> : <p>Dieses Feld ist noch keiner Dokumentart zugeordnet.</p>}
                {locked ? <p>Dieses Basisfeld ist geschützt.</p> :
                  <div className="actions">
                    <button onClick={() => setChange({action: 'rename', field: definition})}><Pencil/>Umbenennen</button>
                    <button disabled={!!uses.length} onClick={() => setChange({action: 'delete', field: definition})}>
                      <Trash2/>Löschen</button>
                    {!!uses.length && <p>Zum Löschen zuerst die direkten Zuordnungen entfernen.</p>}
                  </div>}
              </>}
            </div>
          </div>
        })}
      </div>}
    {cleanup && <ConfirmDelete title="Unbenutzte Felder löschen?" cancel={() => setCleanup(undefined)}
      remove={async () => {
        await api<void>('/property-fields/delete-unused', {
          method: 'POST', headers: {'Content-Type': 'application/json'},
          body: JSON.stringify({fields: Object.fromEntries(cleanup.map(({id, name, type}) => [id, {name, type}]))})
        })
        setCleanup(undefined)
        setExpanded(undefined)
        await load()
      }}>
      <p>Diese Felder aus dem gesamten Katalog werden dauerhaft gelöscht, unabhängig vom Suchfilter.</p>
      <ul>{cleanup.map(field => <li key={field.id}>{field.name} · {fieldTypes[field.type].label}</li>)}</ul>
    </ConfirmDelete>}
    {change && <FieldDialog change={change} cancel={() => setChange(undefined)} saved={field => {
      setChange(undefined)
      setExpanded(field?.id)
      if (field && !field.name.toLowerCase().includes(filter)) setQuery('')
      void load()
    }}/>}
  </section>
}

function FieldDialog({change, cancel, saved}: {
  change: Change, cancel: () => void, saved: (field?: FieldDefinition) => void
}) {
  const dialog = useRef<HTMLDialogElement>(null)
  const [name, setName] = useState(change.action === 'create' ? '' : change.field.name)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  useEffect(() => {
    const element = dialog.current!
    element.showModal()
    element.querySelector('input')?.select()
    return () => element.close()
  }, [])

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (busy) return
    const data = new FormData(event.currentTarget)
    setBusy(true)
    setError('')
    try {
      if (change.action === 'delete') {
        await api<void>('/property-fields/' + change.field.id, {method: 'DELETE'})
        saved()
      } else {
        const creating = change.action === 'create'
        const type = creating ? data.get('type') : change.field.type
        saved(await api<FieldDefinition>(creating ? '/property-fields' : '/property-fields/' + change.field.id, {
          method: creating ? 'POST' : 'PUT', headers: {'Content-Type': 'application/json'},
          body: JSON.stringify({name: name.trim(), type})
        }))
      }
    } catch (e) {
      setError(e instanceof Error && !(e instanceof TypeError) ? e.message : 'Server nicht erreichbar. Bitte erneut versuchen.')
      setBusy(false)
    }
  }

  return <dialog ref={dialog} aria-labelledby="field-title" onCancel={event => busy ? event.preventDefault() : cancel()}>
    <form onSubmit={submit}>
      <h2 id="field-title">{change.action === 'create' ? 'Neues Feld' :
        change.action === 'rename' ? 'Feld umbenennen' : 'Feld löschen?'}</h2>
      {change.action === 'delete' ? <p>„{name}“ wird dauerhaft aus dem Feldkatalog entfernt.</p> : <>
        <label>Feldname<input required value={name} disabled={busy} placeholder="z. B. Kundennummer"
          onChange={event => setName(event.target.value)}/></label>
        {change.action === 'create' ? <>
          <label>Datentyp<select name="type" disabled={busy}>
            {Object.entries(fieldTypes).map(([type, {label}]) => <option key={type} value={type}>{label}</option>)}
          </select></label>
          <p>Der Datentyp lässt sich nach dem Anlegen nicht mehr ändern.</p>
        </> : <p>Der neue Name gilt für alle Dokumentarten ohne eigenen Anzeigenamen.</p>}
      </>}
      {error && <p role="alert">{error}</p>}
      <div className="actions">
        <button type="button" disabled={busy} onClick={cancel}>Abbrechen</button>
        <button className={change.action === 'delete' ? 'danger' : 'primary'} disabled={busy || !name.trim()}>
          {change.action === 'create' ? 'Anlegen' : change.action === 'rename' ? 'Speichern' : 'Löschen'}
        </button>
      </div>
    </form>
  </dialog>
}
