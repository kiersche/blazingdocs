# Produktvision: Blazingdocs

Diese Beschreibung entwickelt die am 8. November 2026 erläuterte Produktidee
weiter. Sie beschreibt das Zielbild, nicht den geprüften Funktionsumfang.

## Zweck und Nutzung

Blazingdocs ist ein Dokumentenmanagementsystem für den persönlichen Privatgebrauch.
Es soll das Ablegen und Wiederfinden von Schriftstücken erleichtern, etwa von
Versicherungsschreiben und Rechnungen für das Auto. Die Erfassung soll so wenig
Aufwand verursachen, dass das System im Alltag tatsächlich genutzt wird.

Der gewünschte Ablauf:

1. Papierdokumente einscannen und die Dateien in Blazingdocs hochladen.
2. Dokumente mit Kategorien und Dokumentarten erschließen.
3. Bei Bedarf den Aufbewahrungsort des Papieroriginals hinterlegen.
4. Dokumente über Metadaten, kombinierbare Filter und Volltextsuche wiederfinden.
5. Den tatsächlichen Dokumentinhalt direkt in einem eingebetteten Web-Viewer lesen.

Dokumente und Kategorien stehen in einer m:n-Beziehung (many-to-many).
Ein Dokument kann mehreren Kategorien zugeordnet sein, und eine Kategorie kann
mehrere Dokumente enthalten. So lässt sich etwa eine chronologische Liste der
Dokumente in „Auto“ auf Rechnungen mit der Kategorie „steuerrelevant“ eingrenzen.
Welche Informationen als Kategorie oder Dokumentart modelliert werden, ist noch
fachlich zu klären.

Die Volltextsuche soll OCR-Text gescannter PDFs nutzen; ob OCR
beim Import ausgeführt wird oder bereits vorhandenen Text voraussetzt, ist offen.
Eine schnelle, indexgestützte Suche ist gewünscht; die Technik ist nicht festgelegt.

## Dokumentarten und Metadaten

Die einzige Basis-Dokumentart „Dokument“ soll als Seed-Datensatz mitgeliefert
werden. Auch Administratoren dürfen sie und ihre Felddefinitionen vorerst
weder ändern noch löschen oder verschieben. Dokumente können dauerhaft dieser
Art angehören. Sie bietet drei optionale, für den Code stabil identifizierbare
Felder an – Titel, Dokumentdatum und Notizen. Das Dokumentdatum ist ein
Kalendertag ohne Uhrzeit oder Zeitzone. Die Zeitpunkte `DocumentCreatedTime`
und `DocumentModifiedTime` setzt das System direkt am `Document`.

Für den Titel soll die Oberfläche einen editierbaren Vorschlag anbieten.
Vorrang hat auslesbarer Dokumenttext einschließlich OCR-Text. Fehlt ein
brauchbarer Vorschlag, dient ein aussagekräftiger Dateiname als Grundlage,
sonst „Neues Dokument - [Zeitstempel]“. Eine separate Bezeichnung entfällt.
Asynchrone Vorschläge aus OCR oder KI dürfen Nutzereingaben nie überschreiben.

Jede weitere Dokumentart hat genau eine übergeordnete Art. Die Hierarchie ist
zyklenfrei. Für den ersten Durchstich ist die Folge „Dokument → Korrespondenz
→ Rechnung“ vorgesehen. Ein Filter in Suche oder Übersicht umfasst die gewählte
Art und sämtliche Nachfahren.

Eine Dokumentart erbt alle `PropertyFields` ihrer Vorfahren. Neue Felder stehen
auch bestehenden Nachfahren zur Verfügung. Eine Unterart kann den Anzeigenamen
eines geerbten Felds ändern, etwa „Dokumentdatum“ in „Rechnungsdatum“. Identität
und Datentyp bleiben erhalten. Auch Empfehlung und Anzeigereihenfolge lassen
sich überschreiben. Für jede dieser drei Einstellungen gilt unabhängig der
nächstgelegene gesetzte Wert in der Vererbungskette.
Client und Backend sollen die Regeln prüfen und die API verständliche
Validierungsfehler liefern.

Felddefinitionen haben einen eigenen Katalog. Ihre Namen sind unabhängig von
Groß- und Kleinschreibung eindeutig. Mehrere Arten können dasselbe Feld auch
ohne gemeinsame Vererbung nutzen. Anzeigename, Empfehlung und Reihenfolge
gehören zur direkten Zuordnung. Geerbte Felder werden separat angepasst.
Pro Vererbungspfad darf ein Feld nur einmal direkt zugeordnet sein.

Beim Anlegen und Bearbeiten einer Dokumentart lässt sich die spätere
Metadatenerfassung ohne Beispieldokument ausprobieren. Der Entwurf umfasst
auch neue Felddefinitionen und wird als Ganzes gespeichert oder verworfen.
Geerbte Felder bleiben sichtbar. Eine Kopie einer Dokumentart verwendet
dieselben Felddefinitionen und besitzt eigene Zuordnungen und Anpassungen.

Beim Löschen einer Dokumentart ohne Dokumente und Unterarten entfallen ihre
Zuordnungen und Anpassungen. Unbenutzte Felddefinitionen lassen sich getrennt
nach Bestätigung löschen. Langfristig soll beim Verschieben angeboten werden,
entfallende geerbte Felder als direkte Zuordnungen zu übernehmen. Bis dahin
bleibt ein solcher Wechsel gesperrt.

## Posteingang und spätere Bearbeitung

Dokumente sollen sich auch stapelweise ohne manuelle Metadaten erfassen lassen.
Im Posteingang sollen sie zur späteren Bearbeitung leicht auffindbar sein.
Nutzer sollen ein Dokument auch unverändert als abgearbeitet bestätigen können.
Leere empfohlene Felder verhindern die Freigabe nicht. Eingegebene Werte
müssen zum Datentyp passen. Ohne Freigabezeitpunkt (`DocumentReviewedTime`) erscheint
ein Dokument in der regulären Liste des Posteingangs. Speichern allein ändert daran
nichts. Eine Freigabe lässt sich zurücknehmen. Später soll dieselbe Metadatenerfassung auch direkt beim
Upload mit optionaler sofortiger Freigabe verfügbar sein.

Beim Wechsel der Dokumentart
soll die Oberfläche eine Zuordnung der bisherigen Werte zu den neuen Feldern
vorschlagen. Offen bleibt, ob einzelne Dokumente zusätzliche Felder erhalten können.

### Neue Feldvorschläge für Bestandsdokumente

Erhält eine Dokumentart ein neues `PropertyField`, soll die KI auch für bereits
abgelegte Dokumente einen Wert vorschlagen können. Das gilt ebenso für Dokumente
von Unterarten, die das Feld erben. Bekommt etwa „Korrespondenz“ das Feld
„Absender“, kann die KI auch für vorhandene Rechnungen den Absender ermitteln.

Der Posteingang soll dafür eine eigene Ansicht „Neue Feldvorschläge“ erhalten.
Sie listet Bestandsdokumente mit offenen Vorschlägen auf, auch wenn sie bereits
freigegeben sind. Die bisherige Freigabe bleibt erhalten. Ein Dokument kann
also neue Vorschläge haben und trotzdem als abgearbeitet gelten.

Beim Öffnen soll die Oberfläche gegenüber dem zuletzt geprüften Feldbestand
neu hinzugekommene Felder mit „Neu“ kennzeichnen. Unveränderte Felder bleiben
mit ihren bisherigen Werten zum Vergleich sichtbar. Eine Umbenennung desselben
Felds zählt nicht als neues Feld. Die Kennzeichnung „KI-Vorschlag“ zeigt
unabhängig davon, welche Werte noch zur Prüfung stehen.

Nutzer können jeden Vorschlag übernehmen, vor der Übernahme bearbeiten oder
verwerfen. Sobald alle Vorschläge für ein Dokument bearbeitet sind, verschwindet
es aus dieser Ansicht. Die reguläre Bearbeitung im Posteingang bleibt davon
unabhängig.

## Physische Ablage

Aufbewahrungsorte sind frei benennbare und verschachtelbare Container, keine
geografischen Koordinaten. Beispielsweise liegt ein Dokument im „roten Ordner“,
der wiederum im „Arbeitszimmer“ liegt. Diese Hierarchie soll genügen, um das
Papieroriginal zu finden. Ein frei wählbares Symbol erleichtert die Orientierung.
Es bestimmt weder die Art des Aufbewahrungsorts noch die zulässige Verschachtelung.

Das Datenmodell verwendet `Document` für das erfasste Dokument und
`PhysicalDocument` für sein Papieroriginal. Wenn ein Papieroriginal erfasst ist,
gehört es zu einem verschachtelbaren Aufbewahrungscontainer.

## Benutzeroberfläche

Gewünscht ist eine übersichtliche, ansprechende und schnelle Browseroberfläche.
Suche, Erfassung und Dokumentansicht sollen sich nahtlos anfühlen. Ein gut
eingebetteter Dokument-Viewer ist ein zentraler Teil des Zielbilds.
Je nach Bildschirmgröße und Aufgabe sollen sich Vorschau und Metadatenerfassung
gleichzeitig anzeigen lassen und unterschiedlich viel Platz einnehmen können.

### Einstellungen

Ein eigener Bereich mit separater Navigation bündelt die Verwaltung der
Archivstruktur und später die technischen Einstellungen in getrennten Gruppen.
Vom Archiv aus genügt ein einzelner Einstiegspunkt. Die Rückkehr soll die
zuletzt verwendete Ansicht, Suche und Sortierung erhalten.

### Startseite

Blazingdocs soll beim Start immer zuerst die Übersicht zeigen, unabhängig
vom Füllstand des Posteingangs. Von dort sollen Nutzer Dokumente direkt
ablegen und wiederfinden können.

- **Suche** – Ein zentrales Suchfeld führt zur Suche im gesamten Bestand.
  Später sollen sich Volltextsuche und Metadatenfilter kombinieren lassen.
- **Ablage** – Dateien lassen sich per Schaltfläche oder Drag-and-drop
  hochladen. Beim ersten Start mit leerem Archiv steht der Upload im Vordergrund.
- **Posteingang** – Die Zahl der offenen Dokumente führt direkt zum
  Posteingang. Ist alles abgearbeitet, genügt ein dezenter Hinweis.
- **Angepinnt** – Häufig benötigte Dokumente lassen sich in der
  Dokumentansicht anpinnen und wieder lösen. Der Bereich erscheint mit dem
  ersten Pin.
- **Gespeicherte Suchen** – Benannte Suchabfragen erhalten einen eigenen
  Bereich getrennt von den Dokumenten-Pins. Beim Öffnen zeigt etwa
  „Rechnungen fürs Auto“ alle aktuell passenden Dokumente.
- **Zuletzt geöffnet** – Eine kurze Liste führt direkt zu den zuletzt
  angesehenen Dokumenten. Maßgeblich ist das letzte Öffnen, auch wenn am
  Dokument nichts geändert wurde.

Mit Einführung von Benutzerkonten sollen Pins und Verlauf für jeden
angemeldeten Nutzer persönlich sein. Damit die Übersicht auch auf einem
Raspberry Pi mit Dateispeicher auf dem NAS schnell lädt, soll sie zunächst
ohne PDF-Vorschaubilder und aufwendige Statistiken auskommen.

## Technische Ausgangslage und Entwicklungsrichtung

- Das Backend verwendet C# mit .NET 11 und EF Core 11.
- Das Browser-Frontend verwendet React mit Vite und TypeScript. Der erste
  Durchstich umfasst Dateiimport, Posteingang, PDF-Vorschau und Metadatenerfassung.
  Dateien anderer Formate können heruntergeladen werden.
- PostgreSQL mit Npgsql ist die gewählte relationale Datenbank. Das offizielle
  Image unterstützt auch ARM64 für den Raspberry Pi. Die integrierte Volltextsuche
  ist eine Option für OCR-Texte. Lokal läuft PostgreSQL 19 über Docker Compose
  mit einem Named Volume.
- Backend-Funktionen und Frontend sollen vervollständigt werden.

Weitere Modernisierungsschritte werden einzeln beauftragt.

## Betrieb und Datensicherung

Ein späterer Betrieb auf einem Raspberry Pi soll möglich sein. Dokumentdateien
sollen auf einem NAS oder einer lokal angeschlossenen Platte liegen können.
Containerbetrieb, eventuell direkt auf einem zukünftigen NAS, ist eine Option;
die konkrete Deployment-Methode bleibt offen.

Regelmäßige Backups sollen sowohl die Metadatenbank als auch den Dateispeicher
abdecken. Geplant sind gemeinsame Sicherungen sowie reine Datenbankexporte,
wenn ein passender Dateibestand bereits gesichert ist. Gewünscht sind ein
ZIP-Download und automatische Sicherungen an ein separat konfiguriertes Ziel.
Die gemeinsame Wiederherstellung und die Konsistenz zwischen Metadaten und Dateien
sind noch auszuarbeiten.

## KI-Unterstützung als spätere Erweiterung

Die KI soll Dokumenttexte einschließlich OCR-Text und vorhandene Metadaten
nutzen können. Nutzer entscheiden, welche Vorschläge sie übernehmen, ändern
oder verwerfen. Die KI darf weder gespeicherte Werte noch laufende Eingaben
eigenständig überschreiben. Antworten und Auswertungen sollen sich anhand
anklickbarer Originaldokumente mit möglichst genauen Seitenangaben prüfen lassen.

### Intelligente Erfassung

- **Dokumentart vorschlagen** – Beim Import soll die KI aus den im Archiv
  definierten Dokumentarten die am besten passende vorschlagen, etwa
  „Kfz-Werkstattrechnung“.
- **Feldwerte vorschlagen** – Für die direkten und geerbten `PropertyFields`
  der gewählten Dokumentart soll die KI passende Werte aus dem Dokument
  ermitteln, etwa Rechnungsdatum, Betrag, Rechnungsnummer und Aussteller.
- **Titel vorschlagen** – Aus dem Inhalt soll ein editierbarer Titel entstehen,
  etwa „Inspektion VW Golf – Autohaus Müller – 12.03.2026“. Die oben beschriebene
  Reihenfolge für die Titelermittlung gilt weiterhin.
- **Kategorien vorschlagen** – Zu einer Werkstattrechnung könnten gleichzeitig
  „Auto“, „Wartung“ und „steuerrelevant“ passen.
- **Mögliche Dubletten erkennen** – Beim Import soll ein Hinweis auf bereits
  vorhandene Exemplare erscheinen, auch bei unterschiedlichen Scans desselben
  Schreibens.
- **Bestandsdokumente ergänzen** – Vorschläge für nachträglich hinzugefügte
  Felder sollen sich im Posteingang prüfen lassen.

### Intelligentes Wiederfinden

- **Semantische Suche** – Eine Suche wie „Zeig mir alle Unterlagen zu meiner
  letzten Autoreparatur“ soll auch dann passende Dokumente finden, wenn darin
  nur von einem Austausch der Bremsbeläge die Rede ist.
- **Zusammengehörige Dokumente erkennen** – Zu einer Rechnung soll die KI
  beispielsweise das zugehörige Angebot, die Auftragsbestätigung und eine
  mögliche Mahnung finden und zur Verknüpfung vorschlagen.

### Intelligente Wissenserschließung

- **Dokumentenübergreifender Chat** – Nutzer sollen Fragen zum gesamten Archiv
  stellen und mit Rückfragen vertiefen können, etwa „Wie viel habe ich in den
  letzten drei Jahren für mein Auto ausgegeben?“ und „Wie viel davon entfiel
  auf Reparaturen?“
- **Dokumente zusammenfassen** – Die KI soll die Kernaussagen eines längeren
  Schreibens kurz und verständlich wiedergeben.
- **Fristen und Handlungsbedarf erkennen** – Die KI soll auf geforderte
  Reaktionen und zugehörige Fristen hinweisen und die Fundstellen zeigen.
- **Dokumente vergleichen** – Bei einem neuen Versicherungsvertrag soll die KI
  etwa Änderungen an Beitrag, Selbstbeteiligung und Leistungen gegenüber dem
  Vorjahr herausarbeiten.
- **Auswertungen** – Ein Diagramm könnte beispielsweise zeigen, wie sich die
  Rechnungsbeträge in der Kategorie „Auto“ über die letzten drei Jahre
  entwickelt haben.
  Dafür benötigte strukturierte Daten, ihre Erfassung und fachliche Regeln sind
  noch zu bestimmen.

### Betrieb und Datenschutz

Modell und technische Umsetzung sind offen. Nach einer ersten Recherche kommen
für rechenintensive Schritte voraussichtlich externe Dienste wie Mistral mit
dem Serverless-Tarif infrage. Zu prüfen bleibt, welche Verarbeitung lokal
möglich ist und wie sich durch lokale Vorverarbeitung vermeiden lässt, dass
sensible Daten an externe Dienste gelangen.

Diese Ideen erweitern das Zielbild; sie sind keine Voraussetzung dafür, zuerst
einen nützlichen Ablauf vom Import bis zum Wiederfinden umzusetzen.
