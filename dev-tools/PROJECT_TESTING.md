# 🧪 PROJECT TESTING

<!-- KAT · DEV TOOLS | Vorlagen-Release: v1.0.0 | 2026-11-03 -->

> Mein Testlabor für DAS DING™.
> Hier sammle ich Tests, die ich während der Planung oder Entwicklung durchführen möchte.
> Codex hilft später beim Prüfen, Dokumentieren und Finden weiterer Testfälle.
> **Geplant ≠ Getestet ≠ Bestanden.**

---

## 🎯 PURPOSE

**Was soll getestet werden – und was funktioniert tatsächlich?**

Hier stehen alle geplanten Testfälle und ihre Ergebnisse.

Tests dürfen jederzeit ergänzt werden:

- während der Projektvorbereitung
- während der Entwicklung
- nach dem Auftreten eines Fehlers
- bei späteren Änderungen

Die Testfälle dürfen in einfacher Alltagssprache beschrieben werden.
Codex kann sie bei der Durchführung technisch präzisieren.

<!--
Wenn ein Test zu einer Anforderung aus PROJECT_REQUIREMENTS.md gehört,
kann deren ID angegeben werden, z. B. FR001.

Die Anforderung nicht vollständig kopieren.
PROJECT_REQUIREMENTS.md bleibt die Quelle für die Anforderungen.
Eine Anforderung gilt durch den Testfall allein nicht als geprüft oder bestanden.
Review-Notizen dürfen bei Bedarf auf die Test-ID verweisen, statt das Ergebnis zu kopieren.

Die Platzhalterzeile unten durch echte Tests ersetzen oder entfernen.
-->

---

## 📋 TEST CASES

| ID   | Added by | Test                                                         | Expected Result                                                   | Status |
| ---- | -------- | ------------------------------------------------------------ | ----------------------------------------------------------------- | ------ |
| T001 | KAT      | Start frontend and backend.                                  | Both applications start successfully.                             | Passed |
| T002 | KAT      | Check database migration and seeding.                        | SQLite database is created and contains 8–12 initial products.    | Passed |
| T003 | KAT      | Open Scalar API documentation.                               | All product, order and report endpoints are documented.           | Passed |
| T004 | KAT      | Retrieve all products and a single product.                  | API returns the requested products with HTTP 200.                 | Passed |
| T005 | KAT      | Create a valid product.                                      | Product is saved and API returns HTTP 201 with a Location header. | Passed |
| T006 | KAT      | Update an existing product.                                  | Updated product is saved and API returns HTTP 200.                | Passed |
| T007 | KAT      | Delete an unused product.                                    | Product is removed and API returns HTTP 204.                      | Passed |
| T008 | KAT      | Request, update or delete an unknown product.                | API returns HTTP 404.                                             | Passed |
| T009 | KAT      | Filter products by name, category and price range.           | Only matching products are returned.                              | Passed |
| T010 | KAT      | Submit invalid product data.                                 | API returns HTTP 400 with validation details.                     | Passed |
| T011 | KAT      | Create a valid order with multiple products.                 | Order and order items are saved with server-calculated totals.    | Passed |
| T012 | KAT      | Submit an order with invalid quantities or unknown products. | Invalid order is rejected without saving partial data.            | Passed |
| T013 | KAT      | Retrieve order summaries and order details.                  | Correct order information, quantities and prices are returned.    | Passed |
| T014 | KAT      | Change a product price after placing an order.               | Existing order retains its original purchase price.               | Passed |
| T015 | KAT      | Retrieve a daily sales report.                               | Correct order count, revenue and top three products are returned. | Passed |
| T016 | KAT      | Submit malformed JSON or invalid query parameters.           | API returns an appropriate ProblemDetails response.               | Passed |
| T017 | KAT      | Check global exception handling.                             | Errors return ProblemDetails without exposing stack traces.       | Passed |
| T018 | KAT      | Restart the backend.                                         | Previously saved data remains available.                          | Passed |
| T019 | KAT      | Browse, search and filter products in the frontend.          | Frontend displays matching products from the API.                 | Passed |
| T020 | KAT      | Create, edit and delete products through the frontend.       | Changes are saved through the API and reflected in the UI.        | Passed |
| T021 | KAT      | Place an order through the frontend.                         | Order is successfully submitted and saved.                        | Passed |
| T022 | KAT      | View orders and daily reports in the frontend.               | Correct backend data is displayed.                                | Passed |
| T023 | KAT      | Submit invalid data through the frontend.                    | User receives understandable error feedback.                      | Passed |
| T024 | KAT      | Build the frontend and backend.                              | Both builds complete successfully.                                | Passed |
| T025 | CODEX    | Run frontend lint and check the comment-only diff.            | ESLint passes and removing comments preserves application code.  | Passed |
| T026 | CODEX    | Check CORS and narrow viewport integration.                   | Preflight and allowed local origins work. All four views fit at 390 px. | Passed |
| T027 | CODEX    | Personally review the demo, keyboard and device experience.   | Kat confirms the flows, feedback, focus and visual presentation.  | Manual Check |

<!--
TESTFÄLLE

ID:
- Jeder Test erhält eine eindeutige ID: T001, T002, T003 usw.
- Bereits vergebene IDs nicht wiederverwenden.

Added by:
- KAT: Von Kat vorgegeben oder ausdrücklich beauftragt.
- CODEX: Von Codex selbstständig vorgeschlagen und ergänzt.
- Die ursprüngliche Herkunft bleibt auch nach Bearbeitungen erhalten.

Test:
- Was soll überprüft werden?
- Eine verständliche Beschreibung reicht zunächst.
- Konkrete technische Testschritte dürfen später ergänzt werden.

Expected Result:
- Welches Verhalten wird erwartet?
- Bei Unklarheiten nachfragen oder die Erwartung als ungeklärt markieren.
- Codex darf Erwartungen nicht willkürlich festlegen.

Bei Bedarf zusätzliche Spalten ergänzen, aber die Tabelle kompakt halten.
-->

---

## 🏷️ TEST STATUS

| Status        | Bedeutung                                        |
| ------------- | ------------------------------------------------ |
| Open          | Test geplant, noch nicht ausgeführt              |
| Passed        | Tatsächlich durchgeführt und erfolgreich         |
| Failed        | Durchgeführt, erwartetes Ergebnis nicht erreicht |
| Blocked       | Test aktuell nicht durchführbar                  |
| Manual Check  | Manuelle Überprüfung erforderlich                |
| Retest Needed | Nach einer Änderung erneut zu prüfen             |

<!--
Ein Status beschreibt das aktuelle Prüfergebnis, nicht den Implementierungsstand.

- Open ist auch erlaubt, wenn die Funktion noch nicht implementiert wurde.
- Passed setzt eine tatsächlich erfolgreiche Prüfung voraus.
- Failed bedeutet, dass ein Fehler oder eine Abweichung beobachtet wurde.
- Blocked und Manual Check benötigen eine kurze Begründung.
- Retest Needed wird verwendet, wenn ein früheres Ergebnis nicht mehr
  zuverlässig für den aktuellen Projektstand gilt.

Keine Tests als bestanden markieren, nur weil Code vorhanden ist.
-->

---

## 🔎 TEST RESULTS

**Was wurde tatsächlich geprüft und dabei beobachtet?**

Hier dokumentieren Kat oder Codex die Ergebnisse ausgeführter Tests.

Erfolgreiche Tests brauchen meist nur einen kurzen Nachweis.
Bei Fehlern sollen die Informationen zum Nachvollziehen und Reproduzieren ausreichen.

Geprüft am **2026-12-17** von Codex. Kat hatte Backend-Funktionen und den ersten Produktabruf bereits manuell geprüft. Die Ergebnisse hier stammen aus den aktuellen Wiederholungsprüfungen. HTTP und Chrome nutzten getrennte temporäre SQLite-Dateien mit synthetischen Testdaten. Die Entwicklungsdatenbank blieb laut SHA-256-Vergleich unverändert.

| Testfälle | Ergebnis und Nachweis |
| --------- | --------------------- |
| T001–T003, T018 | Development-API und temporärer Vite-Server gestartet. Frische SQLite-Datei mit Initialmigration, beiden Fremdschlüsseln und zehn Seed-Produkten. Neustart mit derselben Testdatenbank behielt Produkte, Belege und Positionen. `dotnet ef migrations has-pending-model-changes --project backend --no-build` meldete keine Abweichung. OpenAPI enthielt alle neun Fachoperationen und die Start-Route mit Metadaten. Chrome renderte Scalar mit Test-Request-Steuerung. OpenAPI und Scalar waren in Production nicht verfügbar. |
| T004–T010 | HTTP 200 für Liste, Detail und Bearbeitung, 201 mit funktionierendem `Location`, 204 für unbenutztes Produkt und 404 für unbekannte IDs. Name und Kategorie mit unterschiedlicher Groß-/Kleinschreibung inklusive Umlauten, Preisgrenzen einzeln und kombiniert, fehlerhafte Bereiche und DTOs geprüft. |
| T011–T014 | Zwei Bestellungen mit unterschiedlichen Produkten und Mengen gespeichert. Übermittelte Preisfelder änderten weder Einzelpreise noch Positionssummen und Gesamtbetrag. Ungültige und leere Positionen erzeugten keine Teilbestellung. Historische Preise blieben nach Preisanpassung erhalten. Löschen eines bestellten Produkts antwortete 409 und ließ den Beleg bestehen. |
| T015 | Leerer Tag, gefüllter Tag und getrennte UTC-Tage inklusive Datengrenze geprüft. SQL-Log zeigte Zählung, Dezimalsumme, Gruppierung, Sortierung und Limit. Vier verkaufte Produkte ergaben drei Bestseller mit korrektem Tie-Break. Ungültige Datumsangaben ergaben 400. |
| T016–T017 | Fehlerhaftes JSON und ungültige Query-Parameter lieferten ProblemDetails. Ein gezielt ausgelöster Schemafehler in einer temporären SQLite-Datei lieferte in Production 500 mit neutraler Antwort und ohne Stacktrace. |
| T019–T023 | Chrome mit Testprofil und echten API-Requests. Shop: zehn eigene Bilder plus Fallback, kombinierte Filter, Warenkorbmenge, Entfernen, Schätzung und bestätigter Serverbetrag mit absichtlich geändertem Regalpreis, Erfolg und Checkout-Fehler. Inventory: Browserpflichtfelder, API-Validierung, Anlegen, Ändern, Löschen und Konfliktmeldung. Orders: Übersicht und vollständiger Beleg. Reports: gefüllter und leerer Tag. |
| T024–T026 | `dotnet build PloeppsCuriosities.slnx --no-restore --disable-build-servers`, `npm run build` und `npm run lint` erfolgreich. C#-Token und Syntaxbaum, TypeScript/JSX-Ausgabe sowie HTML und CSS nach Entfernen der Kommentare verglichen. CORS mit beiden freigegebenen Origins, Preflight und nicht erlaubtem Origin geprüft. Alle vier Ansichten passten bei 390 px simuliertem Browserfenster ohne horizontalen Seiten-Scroll. |
| T027 | Persönliche Abnahme offen. Kat prüft die Demo auf ihren Geräten, die Tab-Reihenfolge und Fokusanzeige, die Lesbarkeit der Rückmeldungen und die Wirkung des CUTE_COZY-Layouts. |

**Behobene Befunde mit Wiederholungsprüfung**

- Das SQLite-Löschverbot wurde als 500 statt 409 ausgegeben. Der globale Handler übersetzt auch den RESTRICT-Fehler. HTTP und Inventory bestätigen 409 und den erhaltenen Beleg.
- SQLite-`lower()` behandelte Umlaute nicht wie C#. Die Suche verwendet dieselbe kulturunabhängige Kleinschreibung für Eingabe und Datenbank. Die kombinierten Filter finden `Äthermuschel` bei `äTHER` und `Öl` bei `öL`.
- Ungültige Bestellpositionen aus der Serviceprüfung nutzen jetzt ebenfalls `ValidationProblem`. In Chrome zeigt der Shop die Fehlermeldung und behält den Warenkorb.
- Die lokalen HTTP-Profile verwenden jetzt wie der Frontend-Client Port 5090. Die Chrome-Integration lief mit einem separaten Testport und gesetzter API-URL, da die normale Entwicklungsinstanz bereits lief. Die Start-Route ist in OpenAPI benannt. Chrome bestätigt die korrekte englische Dokumentsprache.

<!--
BEISPIELSTRUKTUR – KEIN ECHTES TESTERGEBNIS

### T001 · [Testname]

- Geprüft am: [Datum]
- Durchgeführt von: [KAT / CODEX]
- Methode: [Unit Test / Integration / E2E / Browser / Manuell / ...]
- Ausführung: [Befehl, Testdatei oder Prüfschritte]
- Erwartet: [Falls weitere Details nötig sind]
- Beobachtet: [Tatsächliches Ergebnis]
- Ergebnis: [Passed / Failed / Blocked / ...]
- Fehler / Follow-up: [Nur falls nötig]

Bei fehlgeschlagenen Tests möglichst dokumentieren:
- Was ist schiefgelaufen?
- Welche Fehlermeldung gab es?
- Wie lässt sich das Problem reproduzieren?
- Was sollte als Nächstes untersucht werden?

Bei Blocked oder Manual Check:
- Warum konnte der Test nicht ausgeführt werden?
- Was wird benötigt, um ihn durchzuführen?

Bei einem erneuten Test:
- Aktuellen Status und Nachweis aktualisieren.
- Wichtige frühere Fehlerbefunde bei Bedarf erhalten.
- Keine endlosen Testlauf-Protokolle sammeln.

Keine leeren Detailabschnitte für jeden geplanten Test erstellen.
-->

---

## 🤖 CODEX TEST WORKFLOW

**Wenn Kat Codex ausdrücklich mit dem Testen beauftragt:**

1. Lies die vorhandenen Testfälle und untersuche den tatsächlichen Projektstand.
2. Prüfe, welche Tests aktuell durchgeführt werden können.
3. Führe die möglichen Tests aus und nutze vorhandene Testwerkzeuge.
4. Aktualisiere die Statuswerte anhand der tatsächlichen Ergebnisse.
5. Dokumentiere Beobachtungen, Fehler und relevante Nachweise unter TEST RESULTS.
6. Ergänze sinnvolle fehlende Testfälle und kennzeichne sie mit `CODEX`.
7. Markiere nicht ausführbare Tests als `Blocked` oder `Manual Check`.
8. Gib Kat abschließend eine verständliche Zusammenfassung der Ergebnisse.

<!--
WICHTIG FÜR CODEX

- Ein Testauftrag erlaubt die Durchführung geeigneter vorhandener Tests
  und die Aktualisierung dieser PROJECT_TESTING.md.
- Zusätzliche Testfälle dürfen in der Markdown-Datei ergänzt werden.
- Neue ausführbare Testdateien, Testskripte oder zusätzliche Dependencies
  benötigen eine entsprechende Autorisierung.
- Anwendungscode nicht ungefragt ändern oder reparieren.
- Fehlgeschlagene Tests nicht löschen, abschwächen oder überspringen,
  um ein erfolgreiches Ergebnis zu erzeugen.
- Kats Tests nicht stillschweigend entfernen oder inhaltlich umdeuten.
- Statische Codeanalyse nicht als bestandenen Verhaltenstest ausgeben.
- Nicht ausgeführte Prüfungen niemals als Passed markieren.
- AGENTS.md und Kats ausdrückliche Anweisungen bleiben maßgeblich.

TESTING ≠ FIXING

Fehler finden und dokumentieren ist der Auftrag.
Fehler beheben ist ein separater Auftrag.
-->

---

## 🧭 KAT-REGELN FÜR TESTING

- **Planung ≠ Ausführung ≠ Erfolg.** Ein eingetragener Test ist noch kein Testnachweis.
- **Tests dürfen jederzeit entstehen.** Auch spontan und ohne technische Fachsprache.
- **CODEX-Ergänzungen bleiben erkennbar.** Neue Tests werden eindeutig als CODEX markiert.
- **Nur belegte Ergebnisse eintragen.** Keine erfundenen Testläufe, Prüfungen oder Erfolge.
- **Fehler sind hilfreiche Ergebnisse.** Failed bedeutet: Hier haben wir etwas herausgefunden.
- **Testing ≠ Fixing.** Keine ungefragten Änderungen am Anwendungscode.
- **Keine doppelten Wahrheiten.** Anforderungen gehören in PROJECT_REQUIREMENTS.md, Bauschritte in PROJECT_BUILD_GUIDE.md und der aktuelle Wiedereinstiegsstand in PROJECT_STATE.md.
- **Keine zusätzlichen Agentenregeln.** Zuständigkeiten und Schreibrechte regelt AGENTS.md.
- **Kompakt bleiben.** Ausführliche Details nur dort, wo sie beim Verstehen oder Beheben eines Problems helfen.
- **Eine Datei reicht.** Keine weiteren Testmanagement-Dokumente erzeugen, solange kein echter Bedarf besteht.

---

> 👻 Part of **KAT · DEV TOOLS** · katcoded.de  
> See `DEV_TOOLS_README.md` for information about this toolkit.
