export type Item = {
  id: number, filename: string, title: string | null, created: string, modified: string,
  reviewedAt: string | null, typeId: number
}
export type FieldDefinition = {
  id: number, name: string, type: 'Text' | 'Number' | 'Float' | 'Money' | 'Date' | 'DateTime'
}
export type Field = FieldDefinition & {
  isRecommended: boolean, displayOrder: number, sourceDocumentTypeId: number, isInherited: boolean, hasOverride: boolean
}
export type Kind = {parentId: number | null, id: number, name: string, ancestors: number[], fields: Field[]}
export function treeOrder(types: Kind[], parent: number | null = null): Kind[] {
  return types.filter(type => type.parentId === parent)
    .sort((a, b) => a.name.localeCompare(b.name, 'de'))
    .flatMap(type => [type, ...treeOrder(types, type.id)])
}

export type Category = {id: number, name: string}
export type Edit = {
  paper: {containerId: number, index: number | null} | null
  typeId: number, values: Record<number, string>, categoryIds: number[], modified: string, reviewed: boolean
}
export const titleId = 1, notesId = 3

export async function api<T>(path: string, options?: RequestInit): Promise<T> {
  const response = await fetch('/api' + path, options)
  if (!response.ok) {
    const body = await response.text()
    const message = body.startsWith('"') && response.headers.get('content-type')?.includes('application/json')
      ? JSON.parse(body) as string : body
    throw new Error(response.status === 413 ? 'Datei zu groß.' :
      message.length < 240 && !message.startsWith('{') && message || 'Anfrage fehlgeschlagen (' + response.status + ').')
  }
  return response.status === 204 ? undefined as T : response.json()
}

export const date = (value: string) => new Date(value).toLocaleString('de-DE', {
  dateStyle: 'medium', timeStyle: 'short'
})

export function suggestion(item: Item) {
  const name = item.filename.replace(/\.[^.]+$/, '').replace(/[_-]+/g, ' ').trim()
  return /\p{L}{3}/u.test(name) && !/^(?:img|dsc|scan(?:ner)?|pdf|doc(?:ument)?)[\d\s.]*$|^[0-9a-f ]{16,}$/i.test(name)
    ? name : 'Neues Dokument - ' + date(item.created)
}
