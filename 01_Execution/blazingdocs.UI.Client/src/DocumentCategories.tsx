import { useEffect, useRef, useState } from 'react'
import { ChevronDown, X } from 'lucide-react'
import { api, type Category } from './api'

type Props = {editing: boolean, ids: number[], change: (ids: number[]) => void}

export function DocumentCategories({editing, ids, change}: Props) {
  const [catalog, setCatalog] = useState<Category[]>()
  const [failed, setFailed] = useState(false)

  async function load() {
    setFailed(false)
    try {
      const categories = await api<Category[]>('/categories')
      setCatalog(categories.sort((a, b) => a.name.localeCompare(b.name, 'de', {numeric: true})))
    } catch { setFailed(true) }
  }
  useEffect(() => { void load() }, [])

  const available = catalog?.filter(category => !ids.includes(category.id))
  return <section className="document-categories" aria-labelledby="categories-title">
    <div id="categories-title">Kategorien</div>
    {failed ? <>
      <p role="alert">Kategorien konnten nicht geladen werden.</p>
      <button onClick={load}>Erneut versuchen</button>
    </> : !catalog ? <p role="status">Laden …</p> : <>
      {ids.length > 0 ? <div className="badges">
        {ids.map(id => {
          const name = catalog.find(category => category.id === id)?.name ?? 'Kategorie #' + id
          return <span key={id}>{name}
            {editing && <button aria-label={name + ' entfernen'} onClick={() => change(ids.filter(value => value !== id))}>
              <X/>
            </button>}
          </span>
        })}
      </div> : !editing && <p>Keine Kategorien</p>}
      {editing && !catalog.length && <p>Lege zuerst unter „Einstellungen“ eine Kategorie an.</p>}
      {editing && available && available.length > 0 &&
        <CategoryPicker available={available} add={id => change([...ids, id].sort((a, b) => a - b))}/>}
    </>}
  </section>
}

function CategoryPicker({available, add}: {available: Category[], add: (id: number) => void}) {
  const [query, setQuery] = useState('')
  const [open, setOpen] = useState(false)
  const [active, setActive] = useState(0)
  const list = useRef<HTMLDivElement>(null)
  const matches = available.filter(category => category.name.toLowerCase().includes(query.trim().toLowerCase()))
  const selected = matches[active]

  useEffect(() => {
    if (open) list.current?.children[active]?.scrollIntoView({block: 'nearest'})
  }, [open, active, selected?.id])

  function close() {
    setQuery('')
    setActive(0)
    setOpen(false)
  }

  function choose(id: number) {
    add(id)
    close()
  }

  return <div className="category-picker">
    <div>
      <input role="combobox" aria-label="Kategorie hinzufügen" placeholder="Kategorie hinzufügen"
        aria-expanded={open} aria-autocomplete="list" aria-controls="category-options" autoComplete="off"
        aria-activedescendant={open && selected ? 'category-' + selected.id : undefined}
        value={query} onFocus={() => setOpen(true)} onClick={() => setOpen(true)} onBlur={close}
        onChange={event => { setQuery(event.target.value); setActive(0); setOpen(true) }}
        onKeyDown={event => {
          if (event.nativeEvent.isComposing) return
          if (event.key === 'Escape') close()
          if (event.key === 'Enter' && open && selected) choose(selected.id)
          if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
            event.preventDefault()
            const step = event.key === 'ArrowDown' ? 1 : -1
            if (open && matches.length) setActive((active + step + matches.length) % matches.length)
            setOpen(true)
          }
        }}/>
      <ChevronDown/>
    </div>
    <div ref={list} id="category-options" role="listbox" aria-label="Verfügbare Kategorien" hidden={!open}>
      {matches.map(category => <div key={category.id} role="option" id={'category-' + category.id}
        aria-selected={category === selected} onMouseDown={event => event.preventDefault()}
        onClick={() => choose(category.id)}>{category.name}</div>)}
    </div>
    {open && !matches.length && <p role="status">Keine passende Kategorie</p>}
  </div>
}
