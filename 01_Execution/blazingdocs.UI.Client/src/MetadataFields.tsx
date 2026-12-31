import { Sparkles } from 'lucide-react'
import { notesId, titleId, type Field } from './api'

type Props = {
  fields: Field[]
  values: Record<number, string>
  editing: boolean
  proposal?: string
  onChange: (values: Record<number, string>) => void
}

export function MetadataFields({fields, values, editing, proposal, onChange}: Props) {
  return <>
    {fields.map(field => {
      const value = values[field.id] ?? ''
      const change = (v: string) => onChange({...values, [field.id]: v})
      return <div key={field.id}>
        <label>{field.name}
          {editing && field.isRecommended && <small>empfohlen</small>}
          {!editing ? <strong>{field.type === 'Date' && value ? value.split('-').reverse().join('.') :
            field.type === 'Money' ? value.replace('.', ',') || '–' : value || '–'}</strong> :
            field.id === notesId ? <textarea rows={3} value={value} onChange={e => change(e.target.value)}/> :
            <input type={field.type === 'Date' ? 'date' : 'text'} value={value}
              inputMode={field.type === 'Money' ? 'decimal' : 'text'}
              onChange={e => change(e.target.value)}/>}
        </label>
        {editing && proposal && field.id === titleId && !value && <button className="suggest" onClick={() => change(proposal)}>
          <Sparkles/>Vorschlag übernehmen · {proposal}</button>}
      </div>
    })}
  </>
}
