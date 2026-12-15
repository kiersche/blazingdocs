# blazingdocs
Awesome document management for the user who's got nothing else to do

## Lokale Entwicklung

Die fünf C#-Projekte verwenden .NET 11. Im Hauptverzeichnis:

```powershell
dotnet build blazingdocs.slnx -c Release
```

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
dotnet run --project $server
```

Die Initialmigration setzt eine leere PostgreSQL-Datenbank voraus. Sie übernimmt
keine SQL-Server-Daten. Der lokale Benutzer ist der vom Image angelegte
Administrator. Für den späteren Betrieb eine eingeschränkte Anwendungsrolle vorsehen.

Das Named Volume `postgres-data` bleibt bei `docker compose down` erhalten.
`docker compose down -v` löscht es samt Daten. Das Image verwendet das Passwort
aus `.env` nur bei der Initialisierung. Für einen Neustart genügt
`docker compose up -d --wait postgres`.

### Dateispeicher

Beim Start muss `StorageRootPath` auf einen absoluten Pfad der jeweiligen
Plattform zeigen, etwa `D:/blazingdocs-storage` unter Windows oder
`/mnt/nas/blazingdocs` unter Linux. Der Server benötigt Schreibzugriff.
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

### Frontend und Publish

Der Vite-Build im Verzeichnis `01_Execution/blazingdocs.UI.Client` schreibt
die React-Anwendung nach `wwwroot/client` im Serverprojekt. Für einen Publish
mit Oberfläche zuerst dort `npm run build` mit installierten npm-Abhängigkeiten
ausführen, danach im Hauptverzeichnis `dotnet publish 01_Execution/blazingdocs.UI.Server -c Release`.
