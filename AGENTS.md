# Blazingdocs: Hinweise für KI-Assistenten

## Projektkontext

Lies vor fachlichen oder architektonischen Änderungen [docs/produktvision.md](docs/produktvision.md).
Sie beschreibt den gewünschten Anwendungsfall. Beschriebene Ziele sind kein Nachweis bereits
implementierter Funktionen.

Blazingdocs ist ein privates Dokumentenmanagementsystem. Der künftige fachliche
Fokus liegt auf Dokumenten und dem Wiederfinden ihrer Papieroriginale.

## Orientierung im Repository

- `blazingdocs.slnx`: Solution im Repository-Hauptverzeichnis.
- `01_Execution/`: Web-Host und React-Client (Vite und TypeScript).
- `02_Application/`: Application Services und Contracts.
- `03_Infrastructure/`: Repositories, EF-Core-Persistenz und Dateispeicherung.
- `04_Domain/`: Domänenmodell, fachliche Regeln und Repository-Interfaces.
- `tests/`: Architekturtests beim Solution-Build und separater API-Test.
- `old/`: frühere Projektstruktur mit eigener Solution; nicht mit der Solution
  im Hauptverzeichnis verwechseln.

Dies ist eine Navigationshilfe, keine Vorgabe, die vorhandene Architektur zu
erhalten. Prüfe für eine konkrete Aufgabe den aktuellen Code und die
Projektdateien. Build, Start und lokale Konfiguration sind in der [README.md](README.md) beschrieben.

## C#-Konventionen der aktiven Solution

- Verwende in allen `.cs`-Dateien durchgehend CRLF. Prüfe nach dem Bearbeiten
  die Zeilenenden der gesamten Datei, auch bei kleinen Änderungen.
- Pro Datei genau ein Typ mit gleichnamiger Datei und file-scoped Namespace.
  Historische EF-Migrationen und generierten Code unverändert lassen.
- Methoden auch bei nur einer Anweisung mit geschweiften Klammern schreiben.
  Keine Methodenkörper mit `=>`. Lambdas und Properties bleiben davon unberührt.
- Auch einzelne Anweisungen in Kontrollstrukturen in geschweifte Klammern setzen.
  Vor der nächsten Anweisung derselben Ebene nach einem Block eine Leerzeile
  lassen. Mehrere Leerzeilen hintereinander vermeiden. Stilregeln stehen in
  [`.editorconfig`](.editorconfig).
- Variablen möglichst mit explizitem Typ deklarieren, auch bei `foreach`,
  `out` und Dekonstruktionen. `var` nur verwenden, wenn der Typ nicht benennbar
  ist. Bei eindeutigem Zieltyp `TypeName variableName = new();` verwenden,
  auch mit Konstruktorargumenten entsprechend `new(...)`.
- Controller rufen Anwendungsfälle ausschließlich über Application Services auf.
  Für instanziierbare Dienste jeweils ein eigenes Interface in separater Datei
  definieren und per DI das Interface verwenden. Das gilt auch für Provider und
  andere Hilfsdienste. Domänentypen, reine Datenklassen, statische Helfer und
  vom Framework erzeugte Einstiegspunkte brauchen kein paralleles Interface.
- Namen enden auf `ApplicationService`, `Repository` bzw. `Gateway`. Interfaces
  tragen zusätzlich das Präfix `I`. Repository- und Gateway-Interfaces liegen
  in der Domäne, Application-Service-Interfaces bei den Application Services.
  Eigene Parameter- und Ergebnistypen dieser Schnittstellen sind Domänentypen.
  Entities und DTOs in der Infrastruktur mit `ToDomain()` und statischem
  `FromDomain(...)` abbilden. Für mehrere Mapping-Quellen einen statischen
  `XyzAssembler` verwenden. Repositories übernehmen die Datenzugriffe.
- Methoden mit Verb und Objekt benennen (`LoadDocumentAsync`). Felder,
  Parameter und Variablen fachlich eindeutig benennen, auch wenn der Typ
  schon Auskunft gibt (`DocumentTypeId documentTypeId`, `originalFilename`).
- Asynchrone Methoden enden auf `Async`. Den `CancellationToken` als letzten
  Parameter vom Controller bis zu den Datenbank- und Dateioperationen durchreichen.
- In der Domäne vorhandene fachliche Records wiederverwenden und primitive
  Werte nach Bedeutung kapseln, auch bei IDs und Zeitpunkten. Für Zeitpunkte
  `DateTimeOffset`, für reine Kalenderdaten `DateOnly` verwenden.
  Keine impliziten Konvertierungen für Wertobjekte. Fachlich in der Domäne
  validieren, technische Eingabeformate an der jeweiligen Systemgrenze prüfen.
- Komplexe UI-Daten im Contracts-Projekt als `XyzContract`-Klassen aus
  primitiven Werten, Collections und weiteren Contracts modellieren. Außen
  `XyzRequestContract` bzw. `XyzResponseContract` verwenden. Ein einzelner
  primitiver Parameter wie `int documentId` darf direkt übergeben werden.
  Jeder Contract implementiert `ToDomain()` und statisches `FromDomain(...)`.
  Controller mappen an der HTTP-Grenze. Dateiübertragungen bleiben Streams.
- Architekturregeln mit den automatischen Tests unter
  `tests/blazingdocs.ArchitectureTests` absichern und beim Ändern mitpflegen.

## HTTP-API

- Endpunkte nach fachlicher Verantwortung gruppieren, unabhängig von UI-Ansichten
  und Datenbanktabellen. Eigenständig verwaltbare Ressourcen erhalten eigene
  Controller. Dokumentarten auch für die Navigation über `DocumentTypesController`
  unter `/api/document-types` abrufen.
- Controller, Application Services und Repositories jeweils nach ihrer Aufgabe
  aufteilen. Ein Controller darf mehrere Application Services verwenden.
- Basisrouten nach dem Schema `/api/{resources}` im englischen Plural und in
  kebab-case benennen. Die ID der adressierten Ressource im Pfad übergeben.
  Für abhängige Ressourcen und Zuordnungen sind Unterrouten möglich.
- `GET` zum Lesen, `POST` zum Anlegen, `PUT` zum Aktualisieren und `DELETE` zum
  Löschen verwenden. Anlegen und Aktualisieren in Controller, Application Service
  und Repository trennen. Nur das Frontend darf über eine gemeinsame
  Save-Funktion anhand einer optionalen ID zwischen beiden Operationen wählen.
- Fachliche Aktionen als benannte POST-Unterrouten anbieten, etwa
  `/api/documents/{id}/review` und `/api/documents/{id}/revoke-review`.
  Reines Speichern der Metadaten lässt die Freigabe unverändert. Speichern
  und Freigeben dürfen als expliziter Anwendungsfall atomar erfolgen.
- Komplexe Such- und Filterabfragen über `POST /api/{resources}/query` mit
  Request Contract im Controller der gesuchten Ressource anbieten. Einen
  eigenen Suchcontroller erst bei ressourcenübergreifender Suche einführen.

## Zusammenarbeit

- Unterscheide aktuellen Implementierungsstand, Produktziele und offene Ideen.
- Die langfristigen Wünsche autorisieren keine umfassende Modernisierung oder
  Umstrukturierung ohne einen entsprechenden Arbeitsauftrag.
- C# als Backend ist die Ausgangsbasis. Datenbank, Suchtechnik und
  Deployment sind noch nicht abschließend für die Weiterentwicklung entschieden.
- Berücksichtige bei Architekturentscheidungen den gewünschten privaten Betrieb
  auf einem Raspberry Pi sowie Dateispeicherung auf NAS oder lokaler Platte.
- Halte diese Datei kurz. Dokumentiere dauerhafte fachliche Erkenntnisse in der
  Produktvision und getroffene Architekturentscheidungen bei Bedarf separat mit
  Begründung. Erzeuge keinen manuell zu pflegenden Katalog aller Klassen.
- Aktualisiere die betroffene Dokumentation, wenn eine Änderung ihre Aussagen
  überholt; leite den tatsächlichen Implementierungsstand aus dem Code ab.
