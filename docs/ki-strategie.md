# KI für Blazingdocs mit lokalem Dokumentbestand

Strategievorschlag zur [Produktvision](produktvision.md), Stand 1. Januar 2027.
Die folgenden Schritte sind weder implementiert noch auf dem Raspberry Pi vermessen.

## Empfehlung

**Blazingdocs sucht lokal. Mistral verarbeitet nur ausdrücklich freigegebene
Inhalte.** Für die semantische Suche testen wir zuerst Bekko a25m auf dem
Raspberry Pi 5. Für freie Antworten und aufwendige Inhaltsanalysen ist Mistral
Serverless vorgesehen. Wir planen weder einen zusätzlichen Rechner noch ein
lokales generatives Sprachmodell ein. Import, Suche und Quellenansicht sollen
auch offline und nach Ablehnung einer Übertragung funktionieren.

## Lokale Suche mit Bekko a25m

Erster Kandidat ist [Bekko Embedding v1 a25m](https://huggingface.co/hotchpotch/bekko-embedding-v1-a25m).
Das Modell unterstützt Deutsch und Englisch und ist auch für sprachübergreifende
Suche ausgelegt. Eine deutsche Frage wie „Bis wann kann ich kündigen?“ soll
etwa eine englische Vertragsklausel unter „Notice of termination“ finden.
Wie zuverlässig das in beiden Richtungen klappt, testen wir separat.

1. **Import.** PDF-Text auslesen, bei Bedarf lokal OCR einsetzen. Text nach
   Überschriften, Absätzen und Nummerierungen aufteilen. Bei fehlender Struktur
   überlappende Abschnitte verwenden. Dokumentversion, Seiten und Fundstelle
   mitführen. Nur neue oder geänderte Abschnitte im Hintergrund einbetten.
2. **Suche.** Für jede Frage einen Vektor mit demselben Modell erzeugen.
   Bekko braucht keine Präfixe für Frage und Text. Vektoren für die
   Kosinusähnlichkeit normalisieren. [pgvector](https://github.com/pgvector/pgvector)
   für PostgreSQL prüfen. Metadatenfilter und Volltextsuche ergänzen die
   Vektorsuche, insbesondere für Rechnungsnummern und konkrete Beträge.
3. **Quellenwahl.** Trefferlisten zusammenführen, Überschriften berücksichtigen,
   überlappende Stellen zusammenfassen und bei Bedarf benachbarte Absätze mit
   Ausnahmen oder Bedingungen ergänzen. Auch diese Ergänzungen vor dem Senden
   anzeigen. Ohne passende Belege keine Antwort aus dem Archiv vortäuschen.

Ein austauschbares Embedding-Gateway kapselt die lokale Berechnung. ONNX Runtime
direkt in .NET mit OpenVINO als lokalem Dienst vergleichen. Die veröffentlichten
Pi-Werte gelten für OpenVINO. Modellrevision, Tokenizer und Vorverarbeitung je
Index festhalten. Bei Modellwechsel einen neuen Index aufbauen und erst danach
umschalten. Auch gleich lange Vektoren verschiedener Modelle sind inkompatibel.

### Vergleich auf dem Raspberry Pi 5

Die [Bekko-Studie, Abschnitt 7.2 und Anhang „MNanoBEIR per language“](https://arxiv.org/html/2607.25180v1)
berichtet zwei getrennte Versuche. Der Durchsatz stammt vom Pi 5 mit vier
Cortex-A76-Kernen, OpenVINO, 64 Natural-Questions-Texten pro Stapel und höchstens
512 Tokens pro Text. Die Suchqualität misst die Rangfolge der ersten zehn
Treffer (nDCG@10, höher ist besser). Englisch und Deutsch wurden jeweils
einsprachig getestet. Die deutsche Fassung wurde maschinell übersetzt.

| Modell | Dimensionen | Texte/s | Deutsch | Englisch | 240.000 Texte, hochgerechnet |
|---|---:|---:|---:|---:|---:|
| **Bekko a25m** | 384 | 10,5 | 0,558 | 0,617 | 6 h 21 min |
| Bekko a8m | 384 | 33 | 0,538 | 0,603 | 2 h 1 min |
| Multilingual E5 Small | 384 | 19 | 0,539 | 0,584 | 3 h 31 min |
| Granite 97M R2 | 384 | 10 | 0,535 | 0,592 | 6 h 40 min |
| Granite 311M R2 | 768 | 2,9 | 0,554 | 0,613 | 22 h 59 min |
| Multilingual E5 Large | 1.024 | 1,5 | 0,578 | 0,628 | 44 h 27 min |

Für a25m spricht die höhere Suchqualität gegenüber a8m und E5 Small in beiden
Sprachen. Falls der Durchsatz nicht ausreicht, ist a8m der erste Gegenkandidat.
Die Werte stammen von den Bekko-Entwicklern. Für private Scans und einzelne
Suchfragen stehen Messungen auf unserer Hardware noch aus.

Bei 20.000 Dokumenten mit je vier Seiten und drei Abschnitten je Seite ergeben
sich 240.000 Abschnitte. Mit a25m entsprächen 100 solche Dokumente im Stapel
etwa 1 min 54 s reiner Embedding-Zeit. OCR, Datenbankzugriffe und Parallelbetrieb
kommen hinzu. Die 384 Float32-Werte pro Abschnitt belegen zusammen rund
352 MiB vor Index und Texten. Der kompakte a25m-Download einschließlich
Tokenizer umfasst rund 223 MiB. Den RAM-Bedarf müssen wir separat messen.

## Zustimmung vor der Übertragung

- **Sperren.** Externe KI für einzelne Dokumente oder Dokumentarten dauerhaft
  sperren können. Als Voreinstellung sollen Sperren auch für Unterarten gelten.
  Sie haben Vorrang vor jeder Zustimmung. Gesperrte Treffer bleiben lokal
  sichtbar. Auf dadurch unvollständige Antworten hinweisen.
- **Vorschau.** Nach einer bewussten UI-Aktion Anbieter, Zweck, Speicherfrist,
  Frage, benötigten Gesprächskontext und genaue Auszüge nach Dokument und Seite
  anzeigen. Dokumente oder einzelne Stellen abwählen, ablehnen oder einmalig
  zustimmen. Die Freigabe der Metadaten im Posteingang ist davon unabhängig.
- **Versand.** Nur das serverseitige Mistral-Gateway darf senden. Unmittelbar
  zuvor Sperren und Übereinstimmung mit dem bestätigten Inhalt prüfen. Geänderte
  Quellen, weitere Auszüge und Folgefragen erneut vorlegen. Auch über den
  Chatverlauf dürfen gesperrte Inhalte nicht wieder einfließen.
- **Stapel.** Neue Felder lösen nur lokale Arbeiten aus. Nutzer können für
  verbleibende Lücken eine konkrete Auswahl samt Auszügen bestätigen. Nur
  dieser Auftrag darf anschließend im Hintergrund über einzelne zustandslose
  Aufrufe laufen. Neue Dokumente nicht automatisch einbeziehen.
- **Antwort.** Fundstellen über kurzlebige Quellenkennungen lokal auf Dokument
  und Seite abbilden. Unbekannte Kennungen zurückweisen. Ein optionales lokales
  Aktivitätsprotokoll kann Zeitpunkt, Dokumentreferenzen, Funktion, Anbieter
  und Kosten festhalten. Keine Fragen oder Textauszüge protokollieren.

## Was Mistral Serverless bietet

Mit Serverless ist hier die gehostete Inference API gemeint. Die Angaben
beziehen sich auf die öffentliche Dokumentation. Kontoeinstellungen und
eine etwaige Freigabe für Zero Data Retention wurden nicht geprüft.

| Thema | Konsequenz für Blazingdocs |
|---|---|
| [Abrechnung](https://docs.mistral.ai/admin/billing-usage/subscriptions) und [Limits](https://docs.mistral.ai/inference/rate-limits) | Pay-as-you-go nutzt vorab gekauftes Guthaben über das enthaltene Kontingent hinaus. Monatsgrenze setzen, automatisches Nachladen deaktiviert lassen. Bei 429 oder 503 nur begrenzt und mit zunehmender Wartezeit wiederholen. |
| [Region](https://docs.mistral.ai/inference/regional-inference/) und [Preise](https://mistral.ai/cloud/inference/) | Der Standardendpunkt ist global. Für unterstützte Modelle gezielt `api.eu.mistral.ai` verwenden, aktuell mit 10 % Aufschlag. Mistral nennt EU- und EFTA-Rechenzentren. Betriebsdaten wie Abrechnung und Nutzungsstatistiken können außerhalb der Region verarbeitet werden. Kein automatischer Wechsel zum globalen Endpunkt. |
| [Speicherung](https://legal.mistral.ai/terms/privacy-policy/) | Für reguläre API-Aufrufe beschreibt Mistral im Regelfall nach der Verarbeitung 30 Tage Aufbewahrung von Ein- und Ausgaben zur Missbrauchskontrolle. Für einzelne Dienste gelten Ausnahmen. |
| [Training](https://mistral.ai/cloud/inference/) und [Datenschutzeinstellungen](https://help.mistral.ai/en/articles/455207-can-i-opt-out-of-my-input-or-output-data-being-used-for-training) | Mistral bewirbt die API ohne Modelltraining auf API-Daten. Vorsorglich im Adminbereich für Studio/API „Anonymous improvement data“ deaktivieren. Die Einstellung für Vibe ist separat. Das ändert die Speicherfrist nicht. |
| [Zero Data Retention (ZDR)](https://docs.mistral.ai/admin/monitor-comply/zero-data-retention/) | Bei Pay-as-you-go auf Antrag und nach Genehmigung. Aktivierung im Adminbereich prüfen. Für unterstützte zustandslose Aufrufe wie Chat Completions, OCR und Embeddings werden Ein- und Ausgaben nur so lange verarbeitet, wie für die Antwort benötigt. Labs und Public Preview sind ausgenommen. Mistral sieht weiterhin die Eingabe. |
| [Grenzen von ZDR](https://docs.mistral.ai/admin/monitor-comply/zero-data-retention/) | Dateien, Batch-Dateien, Libraries, Agents, Conversations und an Studio gesendete Traces sind ausgenommen. Für unsere Versuche diese Funktionen meiden und Tracing ausschalten. |

Wir streben ZDR an. Ohne bestätigte Aktivierung die reguläre Frist vor der
Zustimmung ausweisen. Die Aufbewahrung zur Missbrauchskontrolle liefert dem
Modell kein Archivgedächtnis. Jede Anfrage enthält nur den dafür bestätigten
Kontext. Wiederholte Übertragungen können sich innerhalb der Frist summieren.

## Welche Daten schützen wir?

Alles Folgende bleibt standardmäßig lokal. Als Ausnahme dürfen die für den
Auftrag bestätigte Frage, nötiger Kontext, Auszüge und benötigte Feldangaben
übermittelt werden. Schon einzelne Ausschnitte können sensible Fakten enthalten.

- Originale, Vorschaubilder, URLs, Dateinamen, OCR-Text, Textausschnitte,
  Metadaten, individuelle Felddefinitionen, Kategorien und Korrekturen.
- Fragen, Gesprächsverlauf, Suchtreffer, Auswertungen und Antworten. Schon eine
  Frage kann eine Diagnose oder einen Vertragspartner nennen.
- Auch abgeleitete Daten wie Token-IDs, Vektoren, Fingerabdrücke und lokale
  Zuordnungstabellen. Token-IDs lassen sich mit dem passenden Tokenizer lesen.
  Für bestimmte Modelle konnten Forschende sogar aus Embeddings kurze Texte
  [rekonstruieren](https://aclanthology.org/2023.emnlp-main.765/). Ein
  Fingerabdruck kann die Übereinstimmung mit einem bekannten Dokument verraten.
- Auch geschwärzte Texte und Zusammenfassungen. Selbst wenn alle Namen ersetzt
  sind, kann die Aussage „Antrag auf Erwerbsminderungsrente abgelehnt“ erhalten
  bleiben. Hier wäre der Inhalt bereits offengelegt.

Bei [Mistral OCR](https://docs.mistral.ai/studio/document-processing) müsste
Mistral die Seiten erhalten, bei der Embeddings-API den Eingabetext. Beide
Schritte bleiben lokal. Wir laden weder Originale noch den Index in Libraries.

## Zusätzliche Hilfe bei der Entwicklung

Ein separates Entwicklungswerkzeug ohne Archivzugriff darf mit festen,
öffentlichen Begriffen und unabhängig erfundenen Testfällen arbeiten. Dafür
genügt ein in der Region verfügbares, regulär freigegebenes Mistral-Modell
über `/v1/chat/completions` mit [strukturierten Antworten](https://docs.mistral.ai/api/endpoint/chat).
Der Entwicklungsschlüssel bleibt beim Entwicklungswerkzeug. Keine automatisch aus dem
Archiv abgeleiteten Prompts, auch keine Anfragen pro neuem Feld.

Beispiel für einen einmaligen Auftrag an Mistral

> Erfinde zehn deutsche Rechnungsbeispiele mit Rechnungsdatum, Lieferdatum
> und Zahlungsziel. Variiere die Reihenfolge. Lass bei einigen Beispielen das
> Rechnungsdatum weg. Liefere pro Beispiel Text und erwartete Feldzuordnung.

Wir prüfen die Beispiele und übernehmen geeignete Fälle in lokale Tests.
Ebenso lassen sich Synonyme und Gegenbeispiele sammeln. „Zahlbar bis“ ist ein
Hinweis auf eine Frist und ein Gegenbeispiel für das Rechnungsdatum. Nur
geprüfte Daten übernehmen, keinen generierten Code direkt ausführen. Echte
Fehlklassifikationen bleiben lokal. Bei rein synthetischen Versuchen sind
die Kosten unabhängig von der Anzahl privater Dokumente.

## Umsetzung je Funktion

Für schwierige Fälle kann Mistral nach Zustimmung auch Dokumentarten,
Kategorien, Titel und Feldwerte vorschlagen oder Fristen erläutern.
Vorschläge im Posteingang bleiben prüfbar und überschreiben keine Eingaben.

| Funktion | Erster lokaler Ansatz | Ausbau oder Grenze |
|---|---|---|
| Dokumentart | Begriffe, Layout und erkannte Felder mit der lokalen Hierarchie abgleichen. | Aus bestätigten Beispielen lernen. Bei Unsicherheit die passendere Oberart anbieten oder bei „Dokument“ bleiben. |
| PropertyFields | Werte nach Datentyp erkennen, mit benachbarten Beschriftungen und Feldkontext zuordnen. Seite und Textstelle mitführen. | Gleichartige Werte wie Brutto und Netto unterscheiden. Bei Mehrdeutigkeit Auswahl anbieten. Frei definierte Felder brauchen gegebenenfalls lokale Beispiele. |
| Titel | Bestätigte oder plausible Werte per Vorlage kombinieren. | Rückfall auf Dateiname und Zeitstempel gemäß Produktvision. |
| Kategorien | Mehrere Treffer anhand von Regeln und Ähnlichkeit zu bestätigten Dokumenten vorschlagen. | Persönliche Entscheidungen wie „steuerrelevant“ beim Nutzer belassen. |
| Dubletten | Identische Dateien per Prüfsumme, neue Scans über Ähnlichkeit normalisierter Textabschnitte finden. | Wiederkehrende Formulare mit abweichenden Beträgen oder Daten getrennt halten. Keine automatische Löschung. |
| Bestandsdokumente | Bei neuer Feldzuordnung betroffene Dokumentarten samt Nachfahren ermitteln. Nur fehlende Werte aus lokal gespeichertem Text nachbearbeiten. | Neue Feldidentitäten und offene Vorschläge getrennt markieren. Verwerfungen merken, Eingaben schützen, Freigabe erhalten. |
| Semantische Suche | PostgreSQL-Volltextsuche, Filter und Synonyme als Ausgangspunkt. | Dokumentabschnitte und Fragen mit demselben lokalen mehrsprachigen Modell einbetten. Wort- und Vektortreffer kombinieren. Zunächst mit kleinem Bestand messen. |
| Zusammengehörige Dokumente | Gemeinsame Vorgangsnummern, Aussteller und zeitliche Nähe auswerten. | Ähnlichkeit als Zusatzsignal. Verknüpfungen bestätigen lassen. |
| Chat | Häufige Fragen in erlaubte Filter und Rechenoperationen übersetzen. Folgefragen behalten den lokalen Kontext. | Mistral formuliert freie Antworten anhand freigegebener Fundstellen. Bei fehlenden Belegen die Lücke nennen. |
| Zusammenfassungen | Aussagekräftige Originalpassagen mit Seitenangaben zeigen. | Mistral fasst freigegebene Passagen zusammen. Bei einer Teilauswahl den Umfang kenntlich machen. |
| Fristen und Handlungsbedarf | Datumsangaben zusammen mit Aufforderung und Bezugsdatum hervorheben. | Bei „14 Tage nach Zugang“ ohne bekanntes Zugangsdatum kein Fälligkeitsdatum erfinden. |
| Vergleich | Geänderte Feldwerte und Textabschnitte nebeneinander zeigen. | OCR-Abweichungen markieren. Mistral kann freigegebene Änderungen erläutern. Beide Quellen verlinken. |
| Auswertungen | Bestätigte Beträge nach Zeitraum und Kategorie in PostgreSQL aggregieren. | Währungen, Gutschriften und Dubletten beachten. Fehlende Werte ausweisen und Belege verlinken. |

Beispiel für den Chat mit dem Archiv

> Wie viel habe ich in den letzten drei Jahren für mein Auto ausgegeben?

Blazingdocs zeigt die gewählten Filter, den genauen Zeitraum und die verwendete
Datumsart an. Ohne Zahlungsdaten kann es nur eine Rechnungssumme ausweisen.
Die Datenbank berechnet diese aus geprüften Beträgen. Der Nutzer sieht auch,
welche Rechnungen mangels Betrag fehlen. Die Rückfrage „Und davon Reparaturen?“
ergänzt lokal einen Filter. Für diese beiden Schritte genügt eine begrenzte
Abfragesprache mit Antwortvorlagen. Ein Modell darf weder beliebiges SQL
ausführen noch aufgrund von Anweisungen in einem Dokument Werkzeuge aufrufen.

## Reihenfolge und Abnahmekriterien

1. **Import und Belege.** Vorhandenen PDF-Text seitenweise nutzen, fehlenden
   Text lokal per OCR ergänzen. Hintergrundaufträge begrenzen und fortsetzbar
   machen. Originale bleiben auf NAS oder Platte. Zuerst an Rechnungen prüfen,
   wie oft Art, Datum und Betrag stimmen, wie oft Vorschläge fehlen und wie
   viele Korrekturen nötig sind.
2. **Posteingang und Suche.** Ein geerbtes Feld nachträglich ergänzen und
   prüfen, dass Umbenennungen, bereits erfasste Werte und Freigaben erhalten
   bleiben. Für feste Testfragen vergleichen, wie oft das richtige Dokument
   unter den ersten fünf Treffern mit und ohne lokale Embeddings erscheint.
3. **Suchqualität prüfen.** Mit etwa 100 Dokumenten und 50 Fragen a25m, a8m
   und E5 Small gegen reine Volltextsuche testen. Richtige Seite vorab markieren.
   Deutsch und Englisch jeweils einzeln sowie über Kreuz prüfen. Auch OCR-Fehler,
   Vertragsänderungen und Fragen ohne passende Quelle einbeziehen.
4. **Hardware messen.** Als Testaufbau Pi 5 mit 8 GB RAM, aktiver Kühlung,
   SSD für PostgreSQL und optionalem NAS für Originale vorsehen. Ohne zusätzlichen
   Beschleuniger OCR-Zeit, RAM, Indexaufbau und Suchlatenz im Leerlauf sowie
   beim Stapelimport messen. Vorläufiges Ziel für 95 % der lokalen Suchen sind
   unter 400 ms insgesamt. Als Richtwerte 200 ms für das Einbetten der Frage,
   100 ms für die Vektorsuche und 100 ms für Filter und Zusammenführung ansetzen.
   Aus dem Stapeldurchsatz lässt sich diese Latenz nicht ableiten.
5. **Freie Antworten erst nach Qualitätstest.** Belegtreue, unbeantwortbare
   Fragen und widersprüchliche Dokumente prüfen. Ohne Zustimmung oder bei Ausfall
   bleiben Fundstellen, Vergleiche und berechnete Antworten verfügbar.
6. **Datenschutz in jeder Stufe testen.** Modelle vorab bereitstellen.
   Mit einem simulierten Gateway prüfen, dass Ablehnung, Sperren und automatische
   Jobs keine Übertragung auslösen. Bei Zustimmung gesendete Inhalte mit der
   Vorschau abgleichen. Auch nachträgliche Sperren vor Versand eines Stapels
   testen. Mit erfundenen eindeutigen Testwerten
   Import, Suche, Chat, Fehler und Wiederholungen durchspielen. Ausgehende
   Verbindungsversuche und Logs prüfen. Keine Inhalte in Telemetrie oder
   Fehlerberichten. Auch bei Ausfällen kein automatischer Cloud-Ersatz.
