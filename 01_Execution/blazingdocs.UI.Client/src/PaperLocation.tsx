import { useEffect, useRef, useState } from 'react'
import { Archive, Check, ChevronRight, Pencil, Search, X } from 'lucide-react'
import { api } from './api'
import { placeIcons } from './placeIcons'
import { buildTree, endpoint, type Entry, type Place } from './placeTree'
import './paperLocation.css'

export type PaperDraft = {containerId: number, position: string}

export function validPosition(value: string) {
  return value === '' || (/^-?\d+$/.test(value) && Number(value) >= -2147483648 && Number(value) <= 2147483647)
}

function PlacePath({entry}: {entry: Entry}) {
  return <span className="place-path">
    {[...entry.ancestors, entry].map((place, index) => <span key={place.id}>
      {index > 0 && <ChevronRight className="path-arrow" aria-hidden="true"/>}
      {(placeIcons[place.icon] ?? placeIcons.box).image}
      <span>{place.name}</span>
    </span>)}
  </span>
}

export function PaperLocation({editing, paper, change}: {
  editing: boolean, paper: PaperDraft | null, change: (paper: PaperDraft | null) => void
}) {
  const [entries, setEntries] = useState<Entry[]>()
  const [failed, setFailed] = useState(false)
  const [choosing, setChoosing] = useState(false)
  const [attempt, setAttempt] = useState(0)
  const needed = editing || !!paper
  useEffect(() => {
    if (!needed) return
    const controller = new AbortController()
    setFailed(false)
    api<Place[]>(endpoint, {signal: controller.signal}).then(places => setEntries(buildTree(places)))
      .catch(() => { if (!controller.signal.aborted) setFailed(true) })
    return () => controller.abort()
  }, [needed, attempt])

  const current = entries?.find(place => place.id === paper?.containerId)
  const invalid = paper && !validPosition(paper.position)
  return <section className="paper-location" aria-labelledby="paper-title">
    <div id="paper-title">Papieroriginal</div>
    {failed ? <>
      <p role="alert">Aufbewahrungsorte konnten nicht geladen werden.</p>
      <button onClick={() => setAttempt(attempt + 1)}>Erneut versuchen</button>
    </> : !needed ? <p>Kein Ablageort hinterlegt</p> :
      !entries ? <p role="status">Aufbewahrungsorte werden geladen …</p> : <>
        {paper && <div className="paper-summary">
          {current ? <PlacePath entry={current}/> : <p role="alert">Der gewählte Ort ist nicht mehr verfügbar.</p>}
          {!editing && paper.position && <p>Position {paper.position}</p>}
          {editing && <>
            <label>Position im Ablageort <small>optional</small>
              <input inputMode="numeric" placeholder="z. B. 12" value={paper.position}
                aria-invalid={!!invalid} aria-describedby={invalid ? 'position-error' : undefined}
                onChange={event => change({...paper, position: event.target.value})}/>
            </label>
            {invalid && <p role="alert" id="position-error">Bitte eine ganze Zahl zwischen −2147483648 und 2147483647 eingeben.</p>}
          </>}
        </div>}
        {editing && (entries.length ? <div className="paper-actions">
          <button onClick={() => setChoosing(true)}>
            {paper ? <><Pencil/>Ort ändern</> : <><Archive/>Ablageort wählen</>}
          </button>
          {paper && <button aria-label="Zuordnung entfernen" onClick={() => change(null)}><X/>Entfernen</button>}
        </div> : <p>Lege unter „Einstellungen → Aufbewahrungsorte“ deinen ersten Ort an.</p>)}
      </>}
    {choosing && entries && <PlacePicker entries={entries} selected={paper?.containerId}
      close={() => setChoosing(false)} choose={containerId => {
        if (containerId !== paper?.containerId) change({containerId, position: ''})
        setChoosing(false)
      }}/>}
  </section>
}

function PlacePicker({entries, selected, close, choose}: {
  entries: Entry[], selected?: number, close: () => void, choose: (id: number) => void
}) {
  const dialog = useRef<HTMLDialogElement>(null)
  const [query, setQuery] = useState('')
  const terms = query.trim().toLowerCase().split(/\s+/)
  const results = entries.filter(entry => terms.every(term => entry.path.toLowerCase().includes(term)))
  useEffect(() => {
    const element = dialog.current!
    element.showModal()
    return () => element.close()
  }, [])

  return <dialog className="place-picker" ref={dialog} onCancel={close} aria-labelledby="picker-title">
    <h2 id="picker-title">Ablageort wählen</h2>
    <div className="search"><Search/>
      <input type="search" aria-label="Aufbewahrungsorte suchen" placeholder="Ort oder Pfad suchen"
        value={query} onChange={event => setQuery(event.target.value)}
        onKeyDown={event => {
          if (event.key === 'Enter' && results.length === 1 && !event.nativeEvent.isComposing) choose(results[0].id)
        }}/>
    </div>
    <div className="place-results">
      {results.map(entry => <button key={entry.id} aria-pressed={entry.id === selected}
        aria-label={entry.path} onClick={() => choose(entry.id)}>
        <PlacePath entry={entry}/>{entry.id === selected && <Check/>}
      </button>)}
      {!results.length && <p role="status">Kein passender Ablageort</p>}
    </div>
    <button onClick={close}>Abbrechen</button>
  </dialog>
}
