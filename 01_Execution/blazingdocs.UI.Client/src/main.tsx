import { lazy, Suspense, useEffect, useRef, useState } from 'react'
import { createRoot } from 'react-dom/client'
import { ArrowDownUp, BadgeCheck, Check, ChevronRight, CloudUpload, File, Files, FileText,
  Inbox, Layers, Mail, ReceiptText, Search, Upload, X } from 'lucide-react'
import { api, date, titleId, type Item, type Kind } from './api'
import './style.css'

const Editor = lazy(() => import('./Editor'))
const icons = [File, FileText, Mail, ReceiptText, File, BadgeCheck]
function App() {
  const [types, setTypes] = useState<Kind[]>([])
  const [items, setItems] = useState<Item[]>([])
  const [selected, select] = useState<number>()
  const [inbox, setInbox] = useState(true)
  const [filter, setFilter] = useState(0)
  const [query, search] = useState('')
  const [oldest, sort] = useState(false)
  const [status, setStatus] = useState('Laden …')
  const [error, setError] = useState('')
  const [drag, setDrag] = useState(false)
  const input = useRef<HTMLInputElement>(null)
  async function load() {
    try {
      const [catalog, list] = await Promise.all([api<Kind[]>('/document-types'), api<Item[]>('/documents')])
      setTypes(catalog)
      setItems(list)
    } catch { setError('Dokumente konnten nicht geladen werden. Bitte Server und Datenbank prüfen.') }
    finally { setStatus('') }
  }
  useEffect(() => { void load() }, [])
  async function upload(files: FileList) {
    if (status || !files.length) return
    const batch = Array.from(files)
    const errors: string[] = []
    setError('')
    for (const [i, file] of batch.entries()) {
      setStatus('Hochladen · ' + (i + 1) + ' von ' + batch.length)
      const body = new FormData()
      body.append('file', file)
      try { await api('/documents', {method: 'POST', body}) }
      catch (e) { errors.push(file.name + ' – ' + e) }
    }
    setInbox(true)
    setFilter(0)
    search('')
    setError(errors.join(' · '))
    await load()
  }

  const item = items.find(d => d.id === selected)
  const pending = items.filter(d => !d.reviewedAt)
  const group = inbox ? pending : items
  const type = (id: number) => types.find(t => t.id === id)
  const matches = (d: Item, id: number) => !id || d.typeId === id || type(d.typeId)?.ancestors.includes(id)
  const visible = group.filter(d => matches(d, filter) &&
    [d.title, d.filename, type(d.typeId)?.name].join(' ').toLowerCase().includes(query.trim().toLowerCase()))
  if (oldest) visible.reverse()
  const next = visible.find(d => !d.reviewedAt && d.id !== selected)
  if (item) return <Suspense fallback={<p role="status">Dokument wird geladen …</p>}>
    <Editor key={item.id} item={item} types={types} close={() => select(undefined)}
    hasNext={!!next} saved={(advance, edit) => {
      setItems(list => list.map(d => d.id !== item.id ? d : {...d, typeId: edit.typeId, modified: edit.modified,
        title: edit.values[titleId], reviewedAt: edit.reviewed ? d.reviewedAt ?? edit.modified : null}))
      if (advance) select(next?.id)
    }}/>
  </Suspense>
  return <main className="library" onDragOver={e => { e.preventDefault(); setDrag(true) }}
    onDragLeave={e => { if (!e.currentTarget.contains(e.relatedTarget as Node)) setDrag(false) }}
    onDrop={e => { e.preventDefault(); setDrag(false); void upload(e.dataTransfer.files) }}>
    <nav>
      <div className="brand"><span><Layers/></span>Blazingdocs</div>
      <div className="navgroup">
        {[true, false].map(value => <button key={String(value)} aria-pressed={inbox === value}
          onClick={() => {setInbox(value); setFilter(0); search('')}}>
          {value ? <Inbox/> : <Files/>}{value ? 'Posteingang' : 'Alle Dokumente'}
          <span>{value ? pending.length : items.length}</span></button>)}
      </div>
      <h3>Dokumentarten</h3>
      <div className="navgroup kinds">
        {types.map(t => {
          const Icon = icons[t.id] ?? File
          return <button key={t.id} aria-pressed={filter === t.id}
            style={{paddingLeft: 12 + t.ancestors.length * 15}}
            onClick={() => setFilter(filter === t.id ? 0 : t.id)}>
            <Icon/>{t.name}<span>{group.filter(d => matches(d, t.id)).length}</span></button>
        })}
      </div>
    </nav>
    <div className="content">
      <header>
        <div className="search"><Search/><input type="search" aria-label="Dokumente suchen"
          placeholder="Titel, Dateiname oder Dokumentart suchen" value={query} onChange={e => search(e.target.value)}/></div>
        <input hidden ref={input} type="file" multiple onChange={e => {
          if (e.target.files) void upload(e.target.files)
          e.target.value = ''
        }}/>
        <button className="primary" disabled={!!status} onClick={() => input.current?.click()}><Upload/>Dateien hochladen</button>
      </header>
      <section className="overview">
        <div className="heading">
          <h1>{inbox ? 'Posteingang' : 'Alle Dokumente'} <span>{visible.length}</span></h1>
          {filter > 0 && <button onClick={() => setFilter(0)}>{type(filter)?.name}<X/></button>}
          {visible.length > 1 && <button className="sort" onClick={() => sort(!oldest)}><ArrowDownUp/>{oldest ? 'Älteste' : 'Neueste'} zuerst</button>}
        </div>
        {error && <p role="alert">{error}</p>}
        {status ? <p role="status">{status}</p> : visible.length ? <div className="list">
          <div className="row labels"><span>Dokument</span><span>Dokumentart</span><span>Hinzugefügt</span></div>
          {visible.map(d => <button key={d.id} className="row" onClick={() => select(d.id)}>
            <span className="file"><b><FileText/></b><span>{d.title || d.filename}
              <small>{d.title ? d.filename : d.reviewedAt ? 'Freigegeben' : 'Im Posteingang'}</small></span></span>
            <span>{type(d.typeId)?.name}</span><span>{date(d.created)}</span>
            {d.reviewedAt ? <Check aria-label="Freigegeben"/> : <ChevronRight/>}
          </button>)}
        </div> : query || filter ? <div className="empty"><Search/><h2>Keine Treffer</h2>
          <button onClick={() => {search(''); setFilter(0)}}>Filter zurücksetzen</button></div> :
          <div className="empty">
            <div className="art" aria-hidden="true"><i/><i/><i><FileText/></i><b><CloudUpload/></b></div>
            <h2>{items.length ? 'Alles abgearbeitet' : 'Dein erstes Dokument'}</h2>
            <p>Ziehe eine oder mehrere Dateien hierher.<br/>Die Details kannst du später ergänzen.</p>
            <button onClick={() => input.current?.click()}>Dateien auswählen</button>
          </div>}
      </section>
      {drag && <div className="drop"><CloudUpload/>Dateien hier ablegen</div>}
    </div>
  </main>
}

createRoot(document.getElementById('root')!).render(<App />)
