import { api, type Field, type FieldDefinition, type Kind } from './api'

type Assignment = {propertyFieldId: number, displayName: string | null, isRecommended: boolean, displayOrder: number}
export type Adjustments = {name: string | null, isRecommended: boolean | null, displayOrder: number | null}
type Direct = FieldDefinition & {settings: Adjustments}
export type Draft = {
  id?: number, name: string, parentId: number | null, direct: Direct[], overrides: Record<number, Adjustments>
}
export const inherited: Adjustments = {name: null, isRecommended: null, displayOrder: null}

export async function readDraft(kind: Kind, catalog: FieldDefinition[]): Promise<Draft> {
  const path = '/document-types/' + kind.id + '/property-fields'
  const [assignments, overrides] = await Promise.all([
    api<Assignment[]>(path), api<(Adjustments & {id: number})[]>(path + '/overrides')
  ])
  const direct = assignments.map(({propertyFieldId, displayName, isRecommended, displayOrder}) => {
    const field = catalog.find(entry => entry.id === propertyFieldId)
    if (!field) throw new Error('Der Feldkatalog hat sich geändert. Bitte neu laden.')
    return {...field, settings: {name: displayName, isRecommended, displayOrder}}
  })
  return {id: kind.id, name: kind.name, parentId: kind.parentId, direct,
    overrides: Object.fromEntries(overrides.map(({id, ...settings}) => [id, settings]))}
}

export function draftRequest(draft: Draft) {
  function assignment({settings}: Direct) {
    return {displayName: settings.name?.trim() || null, isRecommended: settings.isRecommended, displayOrder: settings.displayOrder}
  }
  const assignments = draft.direct.filter(field => field.id > 0)
    .map(field => ({propertyFieldId: field.id, ...assignment(field)}))
  const newFields = draft.direct.filter(field => field.id < 0)
    .map(field => ({definition: {name: field.name, type: field.type}, assignment: assignment(field)}))
  return {name: draft.name.trim(), parentId: draft.parentId, configuration: {assignments, newFields, overrides: draft.overrides}}
}

export function effectiveFields(draft: Draft, parent?: Kind): Field[] {
  const fields = (parent?.fields ?? []).map(field => {
    const local = draft.overrides[field.id]
    return {...field, name: local?.name || field.name, isRecommended: local?.isRecommended ?? field.isRecommended,
      displayOrder: local?.displayOrder ?? field.displayOrder, isInherited: true, hasOverride: !!local}
  })
  for (const field of draft.direct) {
    const {name, isRecommended, displayOrder} = field.settings
    fields.push({id: field.id, name: name || field.name, type: field.type, isRecommended: isRecommended ?? false,
      displayOrder: displayOrder ?? 0, isInherited: false, hasOverride: false, sourceDocumentTypeId: draft.id ?? 0})
  }
  return fields.sort((a, b) => a.displayOrder - b.displayOrder || a.id - b.id)
}

export function adjust(draft: Draft, id: number, patch: Partial<Adjustments>): Draft {
  if (draft.direct.some(field => field.id === id)) {
    return {...draft, direct: draft.direct.map(field => field.id === id
      ? {...field, settings: {...field.settings, ...patch}} : field)}
  }
  const overrides = {...draft.overrides, [id]: {...inherited, ...draft.overrides[id], ...patch}}
  if (Object.values(overrides[id]).every(value => value === null)) delete overrides[id]
  return {...draft, overrides}
}

export function reorder(draft: Draft, fields: Field[], from: number, to: number) {
  if (from === to || from < 0 || to < 0 || to >= fields.length) return draft
  const sorted = [...fields]
  const [moved] = sorted.splice(from, 1)
  sorted.splice(to, 0, moved)
  const before = sorted[to - 1]?.displayOrder
  const after = sorted[to + 1]?.displayOrder
  const order = before == null ? after - 10 : after == null ? before + 10 : Math.floor((before + after) / 2)
  if ((before == null || order > before) && (after == null || order < after) &&
      order >= -2147483648 && order <= 2147483647) {
    return adjust(draft, moved.id, {displayOrder: order})
  }
  // Adjacent (or equal) integer positions leave no gap for the moved field.
  return sorted.reduce((result, field, i) => adjust(result, field.id, {displayOrder: (i + 1) * 10}), draft)
}

export function canMove(kind: Kind | undefined, target: Kind, types: Kind[]) {
  if (!kind) return true
  if (target.id === kind.id || target.ancestors.includes(kind.id)) return false
  const previous = types.find(type => type.id === kind.parentId)
  if (previous?.fields.some(field => !target.fields.some(candidate => candidate.id === field.id))) return false
  return !types.some(type => (type.id === kind.id || type.ancestors.includes(kind.id)) &&
    type.fields.some(field => !field.isInherited && target.fields.some(candidate => candidate.id === field.id)))
}
