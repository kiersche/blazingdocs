import { useEffect, useRef, useState, type FormEvent } from 'react'
import { Archive, ArrowLeft, Files, Layers, ListTree, Pencil, Plus, Search, Settings, Tag, Tags, Trash2 } from 'lucide-react'
import { api, type Category } from './api'
import { DocumentTypes } from './DocumentTypes'
import { StoragePlaces } from './StoragePlaces'
import { FieldCatalog } from './FieldCatalog'

export const categoriesRoute = '#/settings/categories'
export const typesRoute = '#/settings/document-types'
const placesRoute = '#/settings/physical-document-containers'
const fieldsRoute = '#/settings/property-fields'
export function settingsRoute() {
  const route = location.hash
  return route === placesRoute || route === typesRoute || route === categoriesRoute || route === fieldsRoute ? route : undefined
}
type Change = { action: 'create' } | { action: 'rename' | 'delete', category: Category }

export function SettingsArea({route, guard}: {route: string, guard: {current: boolean}}) {
  return <main className="library settings">
    <nav aria-label="Einstellungen">
      <div className="brand"><span><Layers/></span>Blazingdocs</div>
      <a href="#/"><ArrowLeft/>Zum Archiv</a>
      <h3>Archivstruktur</h3>
      <div className="navgroup">
        <a aria-current={route === typesRoute ? 'page' : undefined} href={typesRoute}><Files/>Dokumentarten</a>
        <a aria-current={route === fieldsRoute ? 'page' : undefined} href={fieldsRoute}><ListTree/>Felder</a>
        <a aria-current={route === categoriesRoute ? 'page' : undefined} href={categoriesRoute}><Tags/>Kategorien</a>
        <a aria-current={route === placesRoute ? 'page' : undefined} href={placesRoute}><Archive/>Aufbewahrungsorte</a>
      </div>
    </nav>
    <div className="content">
      <header><Settings/><strong>Einstellungen</strong></header>
      {route === typesRoute && <DocumentTypes guard={guard}/>}
      {route === fieldsRoute && <FieldCatalog/>}
      {route === categoriesRoute && <Categories/>}
      {route === placesRoute && <StoragePlaces/>}
    </div>
  </main>
}

function Categories() {
  const [categories, setCategories] = useState<Category[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(false)
  const [query, setQuery] = useState('')
  const [change, setChange] = useState<Change>()

  async function loadCategories() {
    setLoading(true)
    setError(false)
    try { setCategories(await api<Category[]>('/categories')) }
    catch { setError(true) }
    finally { setLoading(false) }
  }
  useEffect(() => { void loadCategories() }, [])

  const filter = query.trim().toLowerCase()
  const visible = categories.filter(c => c.name.toLowerCase().includes(filter))
    .sort((a, b) => a.name.localeCompare(b.name, 'de', { numeric: true }))
  const create = <button className="primary" onClick={() => setChange({action: 'create'})}>
    <Plus/>Neue Kategorie</button>

  return <section className="overview categories">
    <div className="heading">
      <h1>Kategorien {categories.length > 0 && <span>{visible.length}</span>}</h1>
      {categories.length > 0 && create}
    </div>
    {loading ? <p role="status">Kategorien werden geladen …</p> :
      error ? <><p role="alert">Kategorien konnten nicht geladen werden.</p>
        <button onClick={loadCategories}>Erneut versuchen</button></> :
      !categories.length ? <div className="empty">
        <b><Tags/></b><h2>Deine erste Kategorie</h2>
        <p>Lege Kategorien wie „Auto“ oder „Steuerrelevant“ für dein Archiv an.</p>
        {create}
      </div> : <div className="list">
        <div className="search"><Search/><input type="search" aria-label="Kategorien suchen"
          placeholder="Kategorien suchen" value={query} onChange={e => setQuery(e.target.value)}/></div>
        {!visible.length && <div className="category-row">
          <p role="status">Keine Treffer</p><button onClick={() => setQuery('')}>Suche zurücksetzen</button>
        </div>}
        {visible.map(category => <div className="category-row" key={category.id}>
          <b><Tag/></b><strong>{category.name}</strong>
          <button aria-label={category.name + ' umbenennen'} title="Umbenennen"
            onClick={() => setChange({action: 'rename', category})}><Pencil/></button>
          <button className="remove" aria-label={category.name + ' löschen'} title="Löschen"
            onClick={() => setChange({action: 'delete', category})}><Trash2/></button>
        </div>)}
      </div>}
    {change && <CategoryDialog change={change} cancel={() => setChange(undefined)}
      saved={category => {
        const remaining = change.action === 'create' ? categories : categories.filter(c => c.id !== change.category.id)
        setCategories(category ? [...remaining, category] : remaining)
        if (category && !category.name.toLowerCase().includes(filter)) setQuery('')
        setChange(undefined)
      }}/>}
  </section>
}

function CategoryDialog({change, cancel, saved}: {
  change: Change, cancel: () => void, saved: (category?: Category) => void
}) {
  const dialog = useRef<HTMLDialogElement>(null)
  const [name, setName] = useState(change.action === 'create' ? '' : change.category.name)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const deleting = change.action === 'delete'
  useEffect(() => {
    const element = dialog.current!
    element.showModal()
    element.querySelector('input')?.select()
    return () => element.close()
  }, [])

  async function submit(event: FormEvent) {
    event.preventDefault()
    if (busy) return
    setBusy(true)
    setError('')
    try {
      if (change.action === 'delete') {
        await api<void>('/categories/' + change.category.id, {method: 'DELETE'})
        saved()
      } else {
        const creating = change.action === 'create'
        saved(await api<Category>(creating ? '/categories' : '/categories/' + change.category.id, {
          method: creating ? 'POST' : 'PUT',
          headers: {'Content-Type': 'application/json'},
          body: JSON.stringify({name: name.trim()})
        }))
      }
    } catch (e) {
      setError(e instanceof Error && !(e instanceof TypeError) ? e.message : 'Server nicht erreichbar. Bitte erneut versuchen.')
      setBusy(false)
    }
  }

  return <dialog ref={dialog} aria-labelledby="category-title"
    onCancel={event => busy ? event.preventDefault() : cancel()}>
    <form onSubmit={submit}>
      <h2 id="category-title">{deleting ? 'Kategorie löschen?' :
        change.action === 'create' ? 'Neue Kategorie' : 'Kategorie umbenennen'}</h2>
      {deleting ? <p>„{name}“ wird dauerhaft aus dem Archiv entfernt.</p> :
        <label>Name<input required value={name} disabled={busy} placeholder="z. B. Auto"
          onChange={e => setName(e.target.value)}/></label>}
      {error && <p role="alert">{error}</p>}
      <div className="actions">
        <button type="button" disabled={busy} onClick={cancel}>Abbrechen</button>
        <button className={deleting ? 'danger' : 'primary'} disabled={busy || (!deleting && !name.trim())}>
          {deleting ? 'Löschen' : change.action === 'create' ? 'Anlegen' : 'Speichern'}
        </button>
      </div>
    </form>
  </dialog>
}
