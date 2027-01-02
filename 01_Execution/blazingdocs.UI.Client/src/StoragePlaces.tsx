import { useEffect, useRef, useState, type FormEvent } from 'react'
import { Archive, ChevronDown, ChevronRight, Pencil, Plus, Search, Trash2 } from 'lucide-react'
import { api } from './api'
import { ConfirmDelete } from './ConfirmDelete'
import { placeIcons, type PlaceIcon } from './placeIcons'
import './storagePlaces.css'

const endpoint = '/physical-document-containers'
type Place = {id: number, name: string, parentId: number | null, icon: PlaceIcon}
type Entry = Place & {ancestors: Place[], path: string, childCount: number}
type Draft = Omit<Place, 'id'> & {id?: number}

function buildTree(places: Place[]) {
  const children = new Map<number | null, Place[]>()
  for (const place of places) {
    const siblings = children.get(place.parentId) ?? []
    siblings.push(place)
    children.set(place.parentId, siblings)
  }
  const entries: Entry[] = []
  function visit(parent: number | null, ancestors: Place[]) {
    const siblings = children.get(parent) ?? []
    siblings.sort((a, b) => a.name.localeCompare(b.name, 'de', {numeric: true}))
    for (const place of siblings) {
      const branch = [...ancestors, place]
      entries.push({...place, ancestors, path: branch.map(item => item.name).join(' › '),
        childCount: children.get(place.id)?.length ?? 0})
      visit(place.id, branch)
    }
  }
  visit(null, [])
  return entries
}

export function StoragePlaces() {
  const [places, setPlaces] = useState<Place[]>([])
  const [loading, setLoading] = useState(true)
  const [failed, setFailed] = useState(false)
  const [collapsed, setCollapsed] = useState<number[]>([])
  const [query, setQuery] = useState('')
  const [draft, setDraft] = useState<Draft>()
  const [deleting, setDeleting] = useState<Entry>()
  const [focusId, setFocusId] = useState<number>()
  const selected = useRef<HTMLButtonElement>(null)

  async function load() {
    setFailed(false)
    setLoading(true)
    try { setPlaces(await api<Place[]>(endpoint)) }
    catch { setFailed(true) }
    finally { setLoading(false) }
  }
  useEffect(() => { void load() }, [])
  useEffect(() => {
    if (focusId !== undefined) {
      selected.current?.focus()
      setFocusId(undefined)
    }
  }, [focusId])

  const tree = buildTree(places)
  const filter = query.trim().toLowerCase()
  const visible = tree.filter(place => filter ? place.path.toLowerCase().includes(filter)
    : !place.ancestors.some(parent => collapsed.includes(parent.id)))
  function create(parentId: number | null) {
    setDraft({name: '', parentId, icon: 'box'})
  }

  function saved(place: Place) {
    setPlaces([...places.filter(item => item.id !== place.id), place])
    const parent = tree.find(item => item.id === place.parentId)
    if (parent) setCollapsed(collapsed.filter(id => id !== parent.id && !parent.ancestors.some(item => item.id === id)))
    setQuery('')
    setDraft(undefined)
    setFocusId(place.id)
  }

  return <section className="overview places">
    <div className="heading">
      <h1>Aufbewahrungsorte {places.length > 0 && <span>{filter ? visible.length : places.length}</span>}</h1>
      {!!places.length && <button className="primary" onClick={() => create(null)}><Plus/>Neuer Ort</button>}
    </div>
    {loading ? <p role="status">Aufbewahrungsorte werden geladen …</p> :
      failed ? <><p role="alert">Aufbewahrungsorte konnten nicht geladen werden.</p>
        <button onClick={load}>Erneut versuchen</button></> :
      !places.length ? <div className="empty">
        <b><Archive/></b><h2>Wo liegen deine Papieroriginale?</h2>
        <p>Beginne zum Beispiel mit dem Arbeitszimmer und füge danach ein Regal und deine Ordner hinzu.</p>
        <button onClick={() => create(null)}><Plus/>Ersten Ort anlegen</button>
      </div> : <div className="list">
        <div className="search"><Search/><input type="search" aria-label="Aufbewahrungsorte suchen"
          placeholder="Ort oder Pfad suchen" value={query} onChange={event => setQuery(event.target.value)}/></div>
        {!visible.length && <div className="category-row">
          <p role="status">Keine Treffer</p><button onClick={() => setQuery('')}>Suche zurücksetzen</button>
        </div>}
        {visible.map(place => {
          const closed = collapsed.includes(place.id)
          const icon = placeIcons[place.icon] ?? placeIcons.box
          return <div key={place.id} className="place-row">
            <div className="place-indent" style={{width: filter ? 0 : Math.min(place.ancestors.length * 22, 170)}}/>
            {!filter && (place.childCount ? <button className="place-fold" aria-expanded={!closed}
              aria-label={place.name + (closed ? ' aufklappen' : ' zuklappen')}
              onClick={() => setCollapsed(closed ? collapsed.filter(id => id !== place.id) : [...collapsed, place.id])}>
              {closed ? <ChevronRight/> : <ChevronDown/>}
            </button> : <span className="place-fold"/>)}
            <button className="place-name" ref={focusId === place.id ? selected : undefined}
              onClick={() => setDraft(place)} aria-label={place.path + ' bearbeiten'}>
              <b title={icon.label}>{icon.image}</b>
              <span>{place.name}
                {filter && place.ancestors.length > 0 && <small>{place.ancestors.map(item => item.name).join(' › ')}</small>}
                {!filter && closed && place.childCount > 0 && <small>{place.childCount} direkt darunter</small>}
              </span><Pencil/>
            </button>
            <button aria-label={'Ort in ' + place.name + ' anlegen'} title="Untergeordneten Ort anlegen"
              onClick={() => create(place.id)}><Plus/></button>
            <button className="remove" aria-label={place.name + ' löschen'} disabled={!!place.childCount}
              title={place.childCount ? 'Zuerst untergeordnete Orte verschieben oder löschen' : 'Löschen'}
              onClick={() => setDeleting(place)}><Trash2/></button>
          </div>
        })}
      </div>}
    {draft && <PlaceDialog initial={draft} tree={tree} cancel={() => setDraft(undefined)} saved={saved}/>}
    {deleting && <ConfirmDelete title="Aufbewahrungsort löschen?" cancel={() => setDeleting(undefined)}
      remove={async () => {
        await api<void>(endpoint + '/' + deleting.id, {method: 'DELETE'})
        setPlaces(places.filter(place => place.id !== deleting.id))
        setDeleting(undefined)
      }}>
      <p>„{deleting.path}“ wird dauerhaft entfernt.</p>
    </ConfirmDelete>}
  </section>
}

function PlaceDialog({initial, tree, cancel, saved}: {
  initial: Draft, tree: Entry[], cancel: () => void, saved: (place: Place) => void
}) {
  const dialog = useRef<HTMLDialogElement>(null)
  const [name, setName] = useState(initial.name)
  const [parentId, setParentId] = useState(initial.parentId)
  const [icon, setIcon] = useState(initial.icon)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const parents = tree.filter(place => place.id !== initial.id && !place.ancestors.some(item => item.id === initial.id))
  useEffect(() => {
    const element = dialog.current!
    element.showModal()
    element.querySelector('input')?.select()
    return () => element.close()
  }, [])

  async function submit(event: FormEvent) {
    event.preventDefault()
    if (busy || !name.trim()) return
    setBusy(true)
    setError('')
    try {
      saved(await api<Place>(initial.id ? endpoint + '/' + initial.id : endpoint, {
        method: initial.id ? 'PUT' : 'POST',
        headers: {'Content-Type': 'application/json'}, body: JSON.stringify({name: name.trim(), parentId, icon})
      }))
    } catch (e) {
      setError(e instanceof Error && !(e instanceof TypeError) ? e.message : 'Server nicht erreichbar. Bitte erneut versuchen.')
      setBusy(false)
    }
  }

  return <dialog className="place-dialog" ref={dialog} aria-labelledby="place-title"
    onCancel={event => busy ? event.preventDefault() : cancel()}>
    <form onSubmit={submit}>
      <h2 id="place-title">{initial.id ? 'Ort bearbeiten' : 'Neuer Aufbewahrungsort'}</h2>
      <fieldset disabled={busy}>
        <label>Name<input required value={name} onChange={event => setName(event.target.value)} placeholder="z. B. Arbeitszimmer"/></label>
        <label>Übergeordneter Ort
          <select value={parentId ?? ''} onChange={event => setParentId(Number(event.target.value) || null)}>
            <option value="">Oberste Ebene</option>
            {parents.map(parent => <option key={parent.id} value={parent.id}>{parent.path}</option>)}
          </select>
        </label>
        <fieldset className="place-symbols">
          <legend>Symbol</legend>
          {Object.entries(placeIcons).map(([key, choice]) => <label key={key}>
            <input type="radio" name="icon" value={key} checked={icon === key} onChange={() => setIcon(key as PlaceIcon)}/>
            {choice.image}{choice.label}
          </label>)}
        </fieldset>
        {error && <p role="alert">{error}</p>}
        <div className="actions">
          <button type="button" onClick={cancel}>Abbrechen</button>
          <button className="primary" disabled={!name.trim()}>{initial.id ? 'Speichern' : 'Anlegen'}</button>
        </div>
      </fieldset>
    </form>
  </dialog>
}
