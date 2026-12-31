import { CalendarDays, CalendarClock, Coins, Hash, Sigma, Type } from 'lucide-react'

export const fieldTypes = {
  Text: {label: 'Text', icon: Type},
  Number: {label: 'Ganzzahl', icon: Hash},
  Float: {label: 'Dezimalzahl', icon: Sigma},
  Money: {label: 'Geldbetrag', icon: Coins},
  Date: {label: 'Datum', icon: CalendarDays},
  DateTime: {label: 'Datum und Uhrzeit', icon: CalendarClock}
}
