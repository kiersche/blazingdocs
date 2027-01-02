import type { PlaceIcon } from './placeIcons'

export const endpoint = '/physical-document-containers'
export type Place = {id: number, name: string, parentId: number | null, icon: PlaceIcon}
export type Entry = Place & {ancestors: Place[], path: string, childCount: number}

export function buildTree(places: Place[]) {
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
