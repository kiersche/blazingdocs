import { Archive, Briefcase, DoorOpen, Folder, House, Mail, Package, Vault } from 'lucide-react'

function pictogram(path: string) {
  return <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeLinecap="round" strokeLinejoin="round">
    <path d={path}/>
  </svg>
}

export const placeIcons = {
  house: {label: 'Haus', image: <House/>},
  room: {label: 'Zimmer', image: <DoorOpen/>},
  cabinet: {label: 'Schrank', image: pictogram('M4 3h16v17H4z M12 3v17 M9 10v3 M15 10v3 M6 20v2 M18 20v2')},
  shelf: {label: 'Regal', image: pictogram('M3 22V3h18v19 M3 11h18 M3 20h18 M6 11V6h4v5 M13 6l2 5 M12 20v-6h6v6')},
  drawer: {label: 'Schublade', image: pictogram('M3 4h18v16H3z M3 12h18 M10 7h4 M10 15h4')},
  archive: {label: 'Archiv', image: <Archive/>},
  box: {label: 'Box', image: <Package/>},
  binder: {label: 'Aktenordner', image: pictogram('M6 3h12v18H6z M9 6h6v5H9z M14 16a2 2 0 1 1-4 0 2 2 0 1 1 4 0')},
  folder: {label: 'Mappe', image: <Folder/>},
  envelope: {label: 'Umschlag', image: <Mail/>},
  safe: {label: 'Tresor', image: <Vault/>},
  briefcase: {label: 'Koffer', image: <Briefcase/>}
}

export type PlaceIcon = keyof typeof placeIcons
