# blazingdocs
Awesome document management for the user who's got nothing else to do

## Lokale Entwicklung

Die fünf Produktivprojekte und das Architekturtestprojekt verwenden .NET 11.
Im Hauptverzeichnis:

```powershell
dotnet build blazingdocs.slnx -c Release
```

Der Solution-Build führt die [Architekturtests](tests/blazingdocs.ArchitectureTests/ArchitectureTests.cs)
automatisch aus. Sie prüfen unter anderem Schichtabhängigkeiten, die injizierten
Controller-Dienste, Mapping-Methoden, implizite Konvertierungen und die Signaturen
asynchroner Methoden sowie die Benennung der HTTP-Contracts. Dafür ist keine
laufende Datenbank nötig. Die API-Tests sind im Abschnitt „Posteingang“ beschrieben.

### C#-Stil

Die SDK-Analyzer prüfen beim Build die in [`.editorconfig`](.editorconfig)
als Fehler konfigurierten Regeln der aktiven Solution. Dazu gehören Klammern
auch bei einzelnen Anweisungen und eine Leerzeile zwischen einem Block und der
nächsten Anweisung derselben Ebene. Die Leerzeilenregeln IDE2000 und IDE2003
sind experimentell und sollten bei SDK-Upgrades geprüft werden.

```powershell
# Automatisch korrigierbare Stilfehler beheben
dotnet format style blazingdocs.slnx --severity error
# Ohne Änderungen prüfen
dotnet format style blazingdocs.slnx --severity error --verify-no-changes
```

Nach dem Ergänzen von Klammern kann ein zweiter Durchlauf für Leerzeilen
nötig sein. Historische EF-Migrationen und generierter Code bleiben ausgenommen.
Die weiteren Konventionen in [AGENTS.md](AGENTS.md), etwa fachlich eindeutige
Namen und ein Typ je gleichnamiger Datei, beim Review prüfen.

### PostgreSQL 19 mit Docker Compose

Die gemeinsame `compose.yaml` enthält bisher nur PostgreSQL. Backend und React-Client
laufen lokal. Für eine neue Installation mit Docker Desktop (Linux-Container)
`.env.example` nach `.env` kopieren und ein zufälliges Passwort setzen
(z. B. 64 zufällige Hex-Zeichen). Die lokale `.env` ist von Git ausgeschlossen.
Den gleichen Wert im Verbindungsstring verwenden. Alternativ zu User Secrets
kann der Server `ConnectionStrings__Blazingdocs` aus der Umgebung lesen.

```powershell
docker compose up -d --wait postgres
$server = '01_Execution/blazingdocs.UI.Server'
dotnet user-secrets set "ConnectionStrings:Blazingdocs" "Host=127.0.0.1;Port=5432;Database=blazingdocs;Username=blazingdocs;Password=<Passwort>" --project $server
dotnet tool restore
dotnet ef database update --project 03_Infrastructure/blazingdocs.Repositories --startup-project $server -- --environment Development
pnpm --dir 01_Execution/blazingdocs.UI.Client install --frozen-lockfile
pnpm --dir 01_Execution/blazingdocs.UI.Client build
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project $server --urls http://127.0.0.1:5000
```

Die Initialmigration setzt eine leere PostgreSQL-Datenbank voraus. Sie übernimmt
keine SQL-Server-Daten. Der lokale Benutzer ist der vom Image angelegte
Administrator. Für den späteren Betrieb eine eingeschränkte Anwendungsrolle vorsehen.

Das Named Volume `postgres-data` bleibt bei `docker compose down` erhalten.
`docker compose down -v` löscht es samt Daten. Das Image verwendet das Passwort
aus `.env` nur bei der Initialisierung. Für einen Neustart genügt
`docker compose up -d --wait postgres`.

### Dateispeicher

In `appsettings.Development.json` ist `StorageRootPath` auf `C:\blazingdocs-fs`
gesetzt. Der Server benötigt Schreibzugriff auf diesen Ordner. Ein vorhandener
User-Secret-Eintrag für `StorageRootPath` überschreibt diesen Wert. Mit
`dotnet user-secrets remove StorageRootPath --project 01_Execution/blazingdocs.UI.Server`
lässt er sich entfernen. Für andere Plattformen einen passenden absoluten
Pfad konfigurieren, etwa `/mnt/nas/blazingdocs` unter Linux.
In der Datenbank steht nur der Pfad darunter, etwa `2026/11/21/abcd1234.xyz`.
Beim Umzug des Bestands die Verzeichnisstruktur beibehalten und den neuen
Hauptordner konfigurieren.

### Manueller Datenbankexport

Bei laufendem Container aus dem Repository heraus in das Benutzerverzeichnis sichern.
Der Dump enthält Schema und Daten ohne Dokumentdateien oder globale PostgreSQL-Rollen.
Für die Wiederherstellung mit `pg_restore` die Zielrolle und eine leere Datenbank vorsehen.

```powershell
$name = "blazingdocs-$(Get-Date -Format yyyyMMdd-HHmmss).dump"
docker compose exec -T postgres pg_dump -U blazingdocs -d blazingdocs -Fc -f "/tmp/$name"
if ($LASTEXITCODE -ne 0) { throw 'Export fehlgeschlagen' }
docker compose cp "postgres:/tmp/$name" "$HOME/$name"
if ($LASTEXITCODE -ne 0) { throw 'Kopieren fehlgeschlagen' }
docker compose exec -T postgres rm -- "/tmp/$name"
```

Für eine vollständige Sicherung auch den passenden Stand von `StorageRootPath`
sichern. Bis es eine koordinierte Sicherung gibt, während beider Schritte alle
Schreibzugriffe pausieren. Sicherungen geschützt und getrennt vom Original aufbewahren.

### Posteingang

Unter [localhost](http://127.0.0.1:5000) eine oder mehrere Dateien auswählen
oder ablegen. Pro Datei entsteht ein Dokument. Leere Dateien werden abgelehnt.
Bei `.pdf` prüft die API zusätzlich die PDF-Signatur. Nur PDFs haben eine
Vorschau. Andere Dateien lassen sich herunterladen und mit Metadaten versehen.
Die lokale Anwendung hat keine Anmeldung. Nur lokal betreiben und mit
vertrauenswürdigen Dateien testen.

`GET /api/documents/{documentId}/file` liefert die Datei als Download mit
ihrem ursprünglichen Namen. Der MIME-Typ ergibt sich aus der Endung dieses
Namens. Bei unbekannter oder fehlender Endung gilt `application/octet-stream`.
Die Zuordnung anhand des Namens ist keine Prüfung des Dateiinhalts.

Die Dokumentdetails zeigen zugewiesene Kategorien als Badges. Beim Bearbeiten
filtert die Eingabe „Kategorie hinzufügen“ die noch verfügbaren Kategorien.
Das × entfernt nur die Zuordnung zum Dokument. „Abbrechen“ verwirft alle
Änderungen am Entwurf. „Speichern“ und „Fertig“ übernehmen die Auswahl
gemeinsam mit den übrigen Metadaten.

Unter **Papieroriginal** zeigt der Editor den vollständigen Ablagepfad mit
den Symbolen aller Aufbewahrungsorte. „Ablageort wählen“ durchsucht alle
Ebenen des Pfads. So findet etwa „Arbeitszimmer Rechnungen“ auch den Ordner
„Rechnungen“ im Regal des Arbeitszimmers. Die Position innerhalb des gewählten
Orts ist eine optionale ganze Zahl. Bei einem Ortswechsel wird sie geleert.
„Entfernen“ löst nur die Zuordnung zum Papieroriginal. Alle Änderungen bleiben
bis „Speichern“ oder „Fertig“ im Entwurf und lassen sich mit „Abbrechen“ verwerfen.

„Speichern“ behält den Bearbeitungsstatus bei. „Fertig“ gibt auch ein Dokument
ohne Metadaten frei. Unter „Alle Dokumente“ lässt es sich wieder in den
Posteingang legen. Die Suche berücksichtigt Titel, ursprünglichen Dateinamen
und Dokumentart. Die Auswahl einer Dokumentart in der Navigation setzt die
Suche zurück und zeigt aus jeder Ansicht alle freigegebenen Dokumente dieser
Art einschließlich ihrer Unterarten. „Alle Dokumente“ enthält auch den Posteingang.
Ein Typwechsel mit wegfallenden Werten erfordert zuerst deren bewusstes
Entfernen und Speichern. Ein automatisches Mapping ist noch offen.

Unter **Einstellungen → Dokumentarten** (`#/settings/document-types`) zeigt
der Baum die Vererbung. Eine neue Art startet unter der ausgewählten Art.
„Duplizieren“ übernimmt die übergeordnete Art, direkte Feldzuordnungen und
Anpassungen in einen neuen Entwurf. Die Felddefinitionen bleiben gemeinsam.
Neue Felder lassen sich im Entwurf anlegen. Mit Drag-and-drop oder den Pfeilen
änderst du die Reihenfolge. Die Formularvorschau zeigt den Entwurf und erlaubt
Testeingaben ohne Dokument. Diese Eingaben werden nie gespeichert.

„Speichern“ übernimmt den ganzen Entwurf in einer Transaktion. „Abbrechen“
verwirft ihn einschließlich neuer Felder. Ein Wechsel der übergeordneten Art
ist gesperrt, wenn bisher geerbte Felder entfallen oder doppelt vorkommen.
Löschen ist nur ohne Dokumente und Unterarten möglich. Die Felddefinitionen
bleiben dabei im Katalog.

Unter **Einstellungen → Felder** (`#/settings/property-fields`) lassen sich
Felder anlegen, umbenennen und nach Bestätigung löschen. Der Datentyp steht
nach dem Anlegen fest. Die Suche findet auch lokale Anzeigenamen, Datentypen
und Dokumentarten. Eine aufgeklappte Zeile zeigt die direkten und geerbten
Verwendungen sowie lokale Anpassungen. Basisfelder sind geschützt und
zugeordnete Felder können erst nach Entfernen aller Zuordnungen gelöscht werden.
„Unbenutzte löschen“ zeigt alle unzugeordneten Felder unabhängig von der
aktuellen Suche und löscht die bestätigte Auswahl gemeinsam.

Unter **Einstellungen → Aufbewahrungsorte** (`#/settings/physical-document-containers`)
lassen sich Orte für Papieroriginale im Baum verwalten. Das Plus neben einem
Ort legt einen Unterort an. Ein Klick auf den Namen öffnet den Dialog zum
Umbenennen, Verschieben oder Wechseln des Symbols. Die Suche berücksichtigt
auch übergeordnete Orte. Nur Orte ohne Unterorte und Papieroriginale lassen
sich löschen. Die Migration `ContainerIcons` gibt bestehenden Orten zunächst
das Symbol „Box“.

Unter **Einstellungen → Kategorien** (`#/settings/categories`) lassen sich
Kategorien auch bei leerem Archiv anlegen, suchen, umbenennen und nach
Bestätigung löschen. Verwendete Kategorien bleiben vor dem Löschen geschützt.
**Zum Archiv** führt in derselben Sitzung zur vorherigen Ansicht mit ihrer
Suche und Sortierung zurück.

Der Client lädt Dokumentarten über `GET /api/document-types` und filtert die
Liste aus `GET /api/documents` lokal. `PUT /api/documents/{documentId}/metadata`
ändert nur die Metadaten. Die POST-Aktionen `review` und `revoke-review` am
Dokument ändern die Freigabe. `update-metadata-and-review` speichert Metadaten
und Freigabe gemeinsam. Alle vier Anfragen enthalten den zuletzt gelesenen
Änderungszeitpunkt `modified`. Bei einem Konflikt antwortet die API mit HTTP 409.

Die Migration `DocumentInbox` liefert die Dokumentarten und Felder mit. IDs
1 bis 99 sind für mitgelieferte Definitionen reserviert. PostgreSQL generiert
bei beiden Tabellen IDs ab 100. Explizite IDs bleiben für Migrationen möglich.
Die [HTTP-API](docs/http-api.md) unterstützt die Verwaltung von Dokumentarten,
Feldern, Kategorien und Ablageorten sowie die kombinierte Dokumentensuche.
Die Basis-Dokumentart und ihre Felddefinitionen bleiben geschützt.

Die Migration `IndependentPropertyFields` übernimmt vorhandene Felder mit
ihren IDs, Empfehlungen und Reihenfolgen in einen gemeinsamen Katalog mit
direkten Zuordnungen. Bei Namenskonflikten meldet sie die betroffenen IDs
und bricht ab. Die Felder vor dem erneuten Versuch im alten Stand eindeutig
benennen. Ein Rückwechsel auf das alte Schema ist nur möglich, solange jedes
Feld genau eine direkte Zuordnung ohne abweichenden Anzeigenamen besitzt.
Die bisherige Unterroute `/api/document-types/{typeId}/property-fields`
verwaltet jetzt Zuordnungen. Felddefinitionen liegen unter `/api/property-fields`.

Beide API-Tests erwarten einen separaten Testserver mit eigener migrierter
Datenbank und eigenem Speicherpfad. Sie hinterlassen Testdokumente.

- `node tests/inbox.mjs http://127.0.0.1:5182` prüft Import, Download,
  Bearbeitung und Freigabe mit PDFs und weiteren Dateiformaten.
- `node tests/catalog.mjs http://127.0.0.1:5182` prüft Verwaltung, Vererbung,
  Zuordnungen, kombinierte Suche und konkurrierende Schreibzugriffe.

### Frontend und Publish

Der Vite-Build im Verzeichnis `01_Execution/blazingdocs.UI.Client` schreibt
die React-Anwendung nach `wwwroot/client` im Serverprojekt. Für einen Publish
mit Oberfläche zuerst dort `pnpm build` mit installierten Abhängigkeiten
ausführen, danach im Hauptverzeichnis `dotnet publish 01_Execution/blazingdocs.UI.Server -c Release`.
