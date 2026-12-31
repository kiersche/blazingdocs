import { useEffect, useRef, useState } from 'react'
import { ArrowDown, ArrowUp, ChevronDown, GripVertical, Plus, RotateCcw, X } from 'lucide-react'
import type { Field, FieldDefinition, Kind } from './api'
import { fieldTypes } from './fieldTypes'
import { adjust, inherited, reorder, type Draft } from './typeDraft'

type Props = {
  draft: Draft, fields: Field[], catalog: FieldDefinition[], types: Kind[], locked: boolean,
  update: (next: Draft) => void
}

export function TypeFields({draft, fields, catalog, types, locked, update}: Props) {
  const [adding, setAdding] = useState(false)
  const [expanded, setExpanded] = useState<number>()
  const [target, setTarget] = useState<number>()
  const blocked = new Set(fields.map(field => field.id))
  for (const kind of types) {
    if (draft.id && kind.ancestors.includes(draft.id)) {
      for (const field of kind.fields) if (!field.isInherited) blocked.add(field.id)
    }
  }

  function add(definition: FieldDefinition) {
    const displayOrder = Math.min(2147483647, (fields.at(-1)?.displayOrder ?? 0) + 10)
    const field = {...definition, settings: {name: null, displayOrder, isRecommended: false}}
    update({...draft, direct: [...draft.direct, field]})
    setExpanded(field.id)
    setAdding(false)
  }

  return <>
    <div className="actions field-heading">
      <strong>Felder ({fields.length})</strong>
      {!locked && <button onClick={() => setAdding(true)}><Plus/>Feld hinzufügen</button>}
    </div>
    {fields.map((field, index) => {
      const id = field.id
      const direct = draft.direct.find(candidate => candidate.id === id)
      const local = direct?.settings ?? draft.overrides[id] ?? inherited
      const base = types.find(type => type.id === draft.parentId)?.fields.find(item => item.id === id)
      const source = types.find(type => type.id === field.sourceDocumentTypeId)
      const definition = direct ?? catalog.find(item => item.id === id)
      return <div key={id} className={'type-field' + (target === index ? ' drop-target' : '')}
        onDragOver={e => {
          if (e.dataTransfer.types.includes('application/x-blazingdocs-field')) {
            e.preventDefault()
            setTarget(index)
          }
        }}
        onDrop={e => {
          e.preventDefault()
          const value = e.dataTransfer.getData('application/x-blazingdocs-field')
          if (value && !locked) update(reorder(draft, fields, Number(value), index))
          setTarget(undefined)
        }}>
        <div className="type-field-row">
          {!locked && <span className="grip" draggable title="Feld verschieben"
            onDragStart={e => e.dataTransfer.setData('application/x-blazingdocs-field', String(index))}
            onDragEnd={() => setTarget(undefined)}><GripVertical/></span>}
          <button className="type-toggle" aria-expanded={expanded === id}
            onClick={() => setExpanded(expanded === id ? undefined : id)}>
            <span>{field.name}<small>{fieldTypes[field.type].label} · {direct
              ? id < 0 ? 'Neu' : 'Direkt' : 'Von ' + source?.name}
              {field.hasOverride && ' · angepasst'}{field.isRecommended && ' · empfohlen'}</small></span>
            <ChevronDown/>
          </button>
          {!locked && <>
            <button disabled={!index} aria-label={field.name + ' nach oben'}
              onClick={() => update(reorder(draft, fields, index, index - 1))}><ArrowUp/></button>
            <button disabled={index === fields.length - 1} aria-label={field.name + ' nach unten'}
              onClick={() => update(reorder(draft, fields, index, index + 1))}><ArrowDown/></button>
            {direct && <button aria-label={field.name + ' entfernen'} onClick={() => {
              update({...draft, direct: draft.direct.filter(item => item.id !== id)})
              setExpanded(undefined)
            }}><X/></button>}
          </>}
        </div>
        {expanded === id && <div className="field-options">
          <p>Felddefinition „{definition?.name}“ · {fieldTypes[field.type].label}</p>
          {!locked && <>
            <div className="type-inputs">
              <label>Anzeigename
                <input value={local.name ?? ''} placeholder={base?.name ?? definition?.name}
                  onChange={e => update(adjust(draft, id, {name: e.target.value || null}))}/>
              </label>
              <label>Empfehlung
                <select value={local.isRecommended === null ? '' : String(local.isRecommended)}
                  onChange={e => update(adjust(draft, id, {isRecommended: e.target.value === '' ? null : e.target.value === 'true'}))}>
                  {base && <option value="">Geerbt ({base.isRecommended ? 'empfohlen' : 'optional'})</option>}
                  <option value="true">Empfohlen</option>
                  <option value="false">Optional</option>
                </select>
              </label>
            </div>
            <div className="reset-options">
              {local.name !== null && <button onClick={() => update(adjust(draft, id, {name: null}))}>
                <RotateCcw/>Anzeigename zurücksetzen</button>}
              {base && local.displayOrder !== null && <button onClick={() => update(adjust(draft, id, {displayOrder: null}))}>
                <RotateCcw/>Reihenfolge erben</button>}
            </div>
          </>}
        </div>}
      </div>
    })}
    {adding && <AddField catalog={catalog} draft={draft} blocked={blocked} add={add} cancel={() => setAdding(false)}/>}
  </>
}

function AddField({catalog, draft, blocked, add, cancel}: {
  catalog: FieldDefinition[], draft: Draft, blocked: Set<number>, add: (field: FieldDefinition) => void, cancel: () => void
}) {
  const dialog = useRef<HTMLDialogElement>(null)
  const [query, setQuery] = useState('')
  const [type, setType] = useState<FieldDefinition['type']>('Text')
  useEffect(() => {
    const element = dialog.current!
    element.showModal()
    return () => element.close()
  }, [])
  const filter = query.trim().toLowerCase()
  const available = catalog.filter(field => !blocked.has(field.id) && field.name.toLowerCase().includes(filter))
  const exists = [...catalog, ...draft.direct].some(field => field.name.toLowerCase() === filter)
  return <dialog ref={dialog} onCancel={cancel} aria-labelledby="add-field-title">
    <h2 id="add-field-title">Feld hinzufügen</h2>
    <label>Feld suchen oder neu anlegen
      <input type="search" placeholder="z. B. Kundennummer" value={query} onChange={e => setQuery(e.target.value)}/>
    </label>
    <div className="field-picker">
      {available.map(field => <button key={field.id} onClick={() => add(field)}>
        <Plus/>{field.name}<small>{fieldTypes[field.type].label}</small>
      </button>)}
    </div>
    {!available.length && <p>{exists ? 'Dieses Feld ist im Vererbungszweig bereits vorhanden.' :
      'Keine passenden Felder im Katalog.'}</p>}
    {filter && !exists && <>
      <label>Datentyp für „{query.trim()}“
        <select value={type} onChange={e => setType(e.target.value as FieldDefinition['type'])}>
          {Object.entries(fieldTypes).map(([value, entry]) => <option key={value} value={value}>{entry.label}</option>)}
        </select>
      </label>
      <p>Das neue Feld wird erst beim Speichern der Dokumentart angelegt.</p>
    </>}
    <div className="actions">
      <button onClick={cancel}>Abbrechen</button>
      {filter && !exists && <button className="primary" onClick={() => add({
        id: Math.min(0, ...draft.direct.map(field => field.id)) - 1, name: query.trim(), type
      })}>Neues Feld übernehmen</button>}
    </div>
  </dialog>
}
