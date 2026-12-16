# Blazingdocs UI Client

Im Client-Verzeichnis mit Node.js 24 und pnpm 11 starten:

```sh
pnpm install --frozen-lockfile
pnpm dev
```

Den [Server mit PostgreSQL](../../README.md) parallel unter
`http://127.0.0.1:5000` starten. Vite leitet `/api` dorthin weiter.
Über **PDFs hochladen** gelangen Dateien in den Dateispeicher und den Posteingang.
Die Vorschau liest eine vorhandene Textebene für einen optionalen Titelvorschlag
auf der ersten Seite. Bei Scans ohne Text dienen Dateiname oder Zeitstempel als
Grundlage. OCR ist noch nicht integriert.

Für den ASP.NET-Core-Host zuerst hier `pnpm build` ausführen. Der Build prüft
die TypeScript-Typen und schreibt den Client einschließlich PDF-Worker nach
`../blazingdocs.UI.Server/wwwroot/client`. Anschließend den Host wie üblich
starten oder veröffentlichen.
