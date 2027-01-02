# HTTP-API für die Dokumentablage

Alle Pfade beginnen mit `/api`. Anfragen und Antworten verwenden JSON, außer beim
Dateitransfer. Die IDs und Zeitpunkte in den Beispielen dienen der Illustration.

## Eine Rechnung ablegen

1. `POST /api/documents` lädt eine Datei als `multipart/form-data` im Feld
   `file` hoch. Die Antwort enthält die neue `id`. Das Dokument liegt im Posteingang.
2. `GET /api/documents/{id}` liefert den aktuellen Bearbeitungsstand.
   `GET /api/document-types` liefert die Dokumentarten mit ihren wirksamen Feldern.
   Die Auswahllisten kommen aus `GET /api/categories` und
   `GET /api/physical-document-containers`.
3. `POST /api/documents/{id}/update-metadata-and-review` speichert alle Angaben und
   die Freigabe gemeinsam. Scheitert eine Zuordnung, bleibt das Dokument unverändert.

```json
{
  "modified": "2026-12-16T08:30:00.123456+00:00",
  "typeId": 3,
  "values": {
    "1": "Winterreifen",
    "2": "2026-12-15",
    "7": "459,90"
  },
  "categoryIds": [12, 17],
  "paper": { "containerId": 9, "index": 4 }
}
```

Die Antwort enthält den gespeicherten Stand einschließlich `reviewed` und eines
neuen `modified`. Den Zeitstempel bei der nächsten Änderung als unveränderte
Zeichenkette zurückschicken. Eine Umwandlung in ein JavaScript-`Date` kann
Mikrosekunden verlieren und dadurch einen Versionskonflikt auslösen.

| Gewünschte Änderung | Aufruf relativ zu `/api/documents/{id}` | Inhalt |
| --- | --- | --- |
| Speichern, Freigabe beibehalten | `PUT /metadata` | wie oben |
| Speichern und freigeben | `POST /update-metadata-and-review` | wie oben |
| Auch ohne Eingaben freigeben | `POST /review` | nur `modified` |
| Zurück in den Posteingang | `POST /revoke-review` | nur `modified` |

**Beim Speichern gelten unterschiedliche Regeln für Felder und Zuordnungen.**

- `values` ist der vollständige Satz der Feldwerte, mit Feld-IDs als Schlüsseln
  und Zeichenketten als Werten. Weggelassene oder leere Werte werden entfernt.
  Würden bei einem Typwechsel belegte Felder entfallen, müssen diese zuerst
  unter der bisherigen Art ausdrücklich geleert und gespeichert werden.
- Ein fehlendes oder auf `null` gesetztes `categoryIds` behält die Zuordnungen bei.
  Ein Array ersetzt die Auswahl, `[]` entfernt alle Kategorien.
- Ein fehlendes oder auf `null` gesetztes `paper` lässt das Papieroriginal unverändert.
  Ein Objekt ersetzt die Zuordnung einschließlich der optionalen Position `index`.
  `{"paper":{"containerId":null}}` entfernt die Zuordnung zum Papieroriginal.

`GET /api/documents/{id}/file` liefert den Dateiinhalt und unterstützt
Bereichsanfragen. Das Löschen von Dokumentdateien gehört nicht zu dieser API.

## Dokumente finden

`GET /api/documents` liefert die vollständige Liste. Für gefilterte oder
seitenweise Ergebnisse gibt es `POST /api/documents/query`.
Alle Filter sind optional und werden mit UND verknüpft.

```json
{
  "typeId": 3,
  "categoryIds": [12, 17],
  "reviewed": true,
  "containerId": 9,
  "dateFrom": "2026-01-01",
  "dateTo": "2026-12-31",
  "text": "Reifen",
  "offset": 0,
  "limit": 50
}
```

- `typeId` schließt alle Unterarten ein. Jede angegebene Kategorie muss zugeordnet
  sein. Eine leere Kategorienliste schränkt die Suche nicht ein.
- `containerId` filtert auf den direkten Ablageort. Untercontainer sind ausgeschlossen.
- `reviewed: false` wählt den Posteingang. Ohne Statusfilter werden beide Zustände berücksichtigt.
- Beide Datumsgrenzen gelten einschließlich und beziehen sich auf das Dokumentdatum.
- `text` sucht ohne Beachtung der Großschreibung in Dateinamen, dem Namen der
  Dokumentart und Textfeldern einschließlich Titel und Notizen. Prozentzeichen
  und Unterstriche gelten wörtlich. Dateiinhalte und OCR werden nicht durchsucht.
- `offset` beginnt bei 0. `limit` hat den Standardwert 50 und erlaubt 1 bis 500.
  Das Ergebnis ist ein Array ohne Gesamtzahl, absteigend nach Erfassung und ID
  sortiert. Jeder Eintrag enthält `id`, `typeId`, `filename`, `title`, `created`,
  `modified` und `reviewedAt`.

## Kategorien, Ablageorte und Dokumentarten verwalten

`GET` auf der Basisroute liefert die Liste, `POST` legt einen Eintrag an.
Mit angehängtem `/{id}` liest `GET` einen Eintrag, `PUT` ersetzt seine Angaben und
`DELETE` löscht ihn. Die ID gehört in den Pfad. Erfolgreiches Anlegen liefert
HTTP 201 und einen `Location`-Header, Löschen liefert HTTP 204.

| Basisroute | Beispiel für POST und PUT |
| --- | --- |
| `/api/categories` | `{"name":"Auto"}` |
| `/api/physical-document-containers` | `{"name":"Roter Ordner","parentId":8,"icon":"binder"}` |
| `/api/document-types` | `{"name":"Werkstattrechnung","parentId":3}` |
| `/api/property-fields` | `{"name":"Kilometerstand","type":"Number"}` |
| `/api/document-types/{typeId}/property-fields` | `{"propertyFieldId":42,"displayName":null,"isRecommended":false,"displayOrder":80}` |

Bei Ablageorten bedeutet ein fehlendes oder leeres (`null`) `parentId` die oberste
Ebene. Das optionale `icon` ist ein reines Anzeigesymbol. Bei POST ohne Symbol
gilt `box`, bei PUT ohne Symbol bleibt das bisherige erhalten. Antworten
enthalten das Symbol. Zulässig sind `house`, `room`, `cabinet`, `shelf`, `drawer`,
`archive`, `box`, `binder`, `folder`, `envelope`, `safe` und `briefcase`.
Unbekannte Symbole führen zu HTTP 400.

Jede neue Dokumentart braucht eine übergeordnete Art. Beide Hierarchien
müssen zyklenfrei bleiben. Die Basisart „Dokument“ (ID 1) und ihre eigenen
Felddefinitionen sind geschützt.

Beim Schreiben einer Dokumentart enthält die Antwort `id`, `name` und `parentId`.
Beim Lesen liefert die API zusätzlich `ancestors` und die wirksamen `fields`
einschließlich Vererbung. Jedes wirksame Feld enthält die ID der Art mit der
direkten Zuordnung (`sourceDocumentTypeId`), den Vererbungsstatus (`isInherited`)
und die Information, ob diese Art selbst eine Überschreibung hat (`hasOverride`).

### Dokumentart mit kompletter Feldkonfiguration speichern

`POST /api/document-types` und `PUT /api/document-types/{id}` akzeptieren optional
`configuration`. Ohne diese Angabe bleiben Zuordnungen und Anpassungen beim
Aktualisieren unverändert. Mit ihr ersetzt die Anfrage die gesamte lokale
Konfiguration in einer Transaktion. Alle drei Sammlungen sind erforderlich.

```json
{
  "name": "Werkstattbeleg",
  "parentId": 1,
  "configuration": {
    "assignments": [
      {"propertyFieldId": 7, "displayName": "Kosten", "isRecommended": true, "displayOrder": 40}
    ],
    "newFields": [
      {
        "definition": {"name": "Kilometerstand", "type": "Number"},
        "assignment": {"isRecommended": false, "displayOrder": 50}
      }
    ],
    "overrides": {"2": {"name": "Belegdatum"}}
  }
}
```

`assignments` enthält die direkten Zuordnungen zu vorhandenen Feldern.
`newFields` legt Definition und Zuordnung gemeinsam an. Die Schlüssel von
`overrides` sind geerbte Feld-IDs. Bei einem Konflikt bleibt auch der Katalog
unverändert. Die Antwort enthält wie bisher die Stammdaten der Dokumentart.
Beim Duplizieren verwendet der Client POST mit den vorhandenen Feld-IDs.

`DELETE /api/document-types/{id}` entfernt die Art samt eigenen Zuordnungen
und Anpassungen. Felddefinitionen bleiben erhalten.

### Feldkatalog und direkte Zuordnungen

1. Mit `POST /api/property-fields` eine Definition anlegen. Die Antwort enthält
   `id`, `name` und `type`. Der Name muss nach dem Trimmen unabhängig von Groß-
   und Kleinschreibung eindeutig sein. Der Datentyp ist unveränderlich.
2. Mit `POST /api/document-types/{typeId}/property-fields` diese ID als
   `propertyFieldId` zusammen mit Empfehlung und Reihenfolge zuordnen.
   `displayName` ist optional. Bei `null` gilt der aktuelle Katalogname.
   Die Zuordnung gilt auch für alle Unterarten. Eine weitere direkte Zuordnung
   derselben ID ist nur in einem unabhängigen Zweig möglich.
3. Mit `PUT /api/document-types/{typeId}/property-fields/{fieldId}` die lokalen
   Einstellungen ersetzen. Die ID im Pfad genügt. `DELETE` auf dieser Route
   entfernt nur die Zuordnung. Werte oder Overrides im betroffenen Teilbaum
   verhindern das Entfernen. Verwendungen in anderen Zweigen bleiben unberührt.

`GET /api/property-fields/{fieldId}/document-types` liefert die direkt
zugeordneten Arten mit `id`, `name` und `parentId`. In Gegenrichtung listet
`GET /api/document-types/{typeId}/property-fields` nur direkte Zuordnungen.
Für die Dokumenterfassung bleibt die aufgelöste Feldliste der Dokumentart maßgeblich.
Eine Definition ohne Zuordnung darf im Katalog bleiben.

`POST /api/property-fields/delete-unused` löscht nach Bestätigung die angegebenen
unbenutzten Felder gemeinsam und liefert 204. Der Client übergibt die angezeigten
Definitionen nach ID, etwa `{"fields":{"42":{"name":"Kilometerstand","type":"Number"}}}`.
Fehlt ein Feld, hat sich dessen Definition geändert oder wird es inzwischen
verwendet, wird die ganze Aktion mit 409 abgelehnt. Neu hinzugekommene Felder
außerhalb der Auswahl bleiben erhalten.

### Geerbte Felder anpassen

`GET /api/document-types/{typeId}/property-fields/overrides` zeigt alle lokalen
Anpassungen. Für ein einzelnes geerbtes Feld gilt
`/api/document-types/{typeId}/property-fields/{fieldId}/override`.
`GET` liest, `POST` erstellt, `PUT` ersetzt und `DELETE` entfernt die Anpassung.

```json
{ "name": "Rechnungsdatum", "isRecommended": true, "displayOrder": 35 }
```

Mindestens eine Einstellung ist erforderlich. Fehlende oder auf `null` gesetzte
Einstellungen werden wieder geerbt. Für jede Einstellung gilt der nächstgelegene
gesetzte Wert. Feld-ID und Datentyp bleiben erhalten. Empfehlungen blockieren
die Freigabe nicht.

| Feldtyp | Beispiel als Wert in `values` |
| --- | --- |
| `Text` | `"Werkstatt"` |
| `Number` | `"42000"` (32-Bit-Ganzzahl) |
| `Float` | `"5.2"` (endliche Gleitkommazahl) |
| `Money` | `"459,90"` (bis zu vier Nachkommastellen) |
| `Date` | `"2026-12-15"` |
| `DateTime` | `"2026-12-15T13:00:00+01:00"` (mit Offset oder Z, mikrosekundengenau, Ausgabe in UTC) |

## Fehler behandeln

- **400** bei ungültigen Werten, unbekannten Zuordnungen, Zyklen oder Änderungen
  geschützter Definitionen. Die UI sollte den Eingabestand erhalten.
- **404** bei fehlender adressierter Ressource.
- **409** bei veraltetem `modified`. Den aktuellen Stand neu laden und die
  Änderungen abgleichen. Doppelte Katalognamen, Zuordnungen im selben
  Vererbungszweig und doppelte Feldanpassungen führen ebenfalls zu 409.
- **409** schützt verwendete Einträge beim Löschen. Dazu zählen Kategorien mit
  Dokumenten, belegte Ablageorte, Eltern mit Kindern, Dokumentarten mit Dokumenten
  sowie Felder mit Zuordnungen, Werten oder Anpassungen.
  Verschieben einer Dokumentart ist gesperrt, wenn dadurch geerbte Felder
  wegfallen oder Felder im verschobenen Teilbaum doppelt zugeordnet würden.

Die ausführbaren Beispiele stehen in [inbox.mjs](../tests/inbox.mjs) und
[catalog.mjs](../tests/catalog.mjs). Beide Tests schreiben Daten und sind für
eine isolierte Testinstanz vorgesehen.
