# 📋 PROJECT REQUIREMENTS

<!-- KAT · DEV TOOLS | Vorlagen-Release: v1.0.0 | 2026-11-03 -->

> Was muss DAS DING™ erfüllen – und was wurde tatsächlich überprüft?
> Anforderungen, Implementierung und Review bleiben getrennt.

---

## 🎯 PURPOSE

Hier stehen die Anforderungen dieses Projekts: **Was muss am Ende funktionieren oder erfüllt sein?**

Die Tabelle zeigt getrennt, ob eine Anforderung bereits **umgesetzt** und ob sie anschließend tatsächlich **geprüft** wurde.

Project: Ploepp's Curiosities
Course: WBS Software Engineering
Deadline: 2026-12-18

Based on Module Project I: Restaurant Orders.
The original requirements are adapted to a curiosity shop.

## 📌 REQUIREMENTS

| ID    | Requirement                                                                                                                                      | Implementation | Review       |
| ----- | ------------------------------------------------------------------------------------------------------------------------------------------------ | -------------- | ------------ |
| FR001 | Create an ASP.NET Core solution and a Minimal API project.                                                                                       | Done           | Passed       |
| FR002 | Configure EF Core with SQLite, ApplicationDbContext, local EF CLI tools and scoped services.                                                     | Done           | Passed       |
| FR003 | Implement Product, Order and OrderItem entities with relationships and Fluent API configuration.                                                 | Done           | Passed       |
| FR004 | Create and apply an initial migration. Apply migrations and seed 8–12 products in Development when the database is empty.                        | Done           | Passed       |
| FR005 | Implement product CRUD endpoints with appropriate HTTP status codes and a Location header for newly created products.                            | Done           | Passed       |
| FR006 | Support optional product filtering by name, category, minimum price and maximum price.                                                           | Done           | Passed       |
| FR007 | Create orders, validate product references, calculate prices server-side and persist orders and order items together.                            | Done           | Passed       |
| FR008 | Provide order summaries and individual order details using DTO projections.                                                                      | Done           | Passed       |
| FR009 | Provide a daily report containing order count, total revenue and the three most sold products by quantity. Perform aggregation in the database.  | Done           | Passed       |
| FR010 | Use request and response DTOs, DataAnnotations and automatic request validation. Return ValidationProblem responses for invalid requests.        | Done           | Passed       |
| FR011 | Implement global exception handling with ProblemDetails and without exposing stack traces.                                                       | Done           | Passed       |
| FR012 | Provide OpenAPI documentation and Scalar in Development. Document endpoint names, summaries and possible responses.                              | Done           | Passed       |
| FR013 | Use a consistent backend folder structure with Endpoints, Dtos, Models, Services, Data and Errors, including migrations and matching namespaces. | Done           | Passed       |
| FR014 | Organize endpoints into product, order and report route groups using extension methods, tags and GUID route constraints.                         | Done           | Passed       |
| FE001 | Implement a React frontend connected to the ASP.NET Core API, including product CRUD, order creation, order views and daily reports.             | Done           | Passed       |

<!--
STATUSWERTE IN V1.0.0 – einfache Ausgangswerte; weitere Zwischenstände bei echtem Bedarf klar benennen:

Implementation:
- Open: Noch nicht begonnen.
- In Progress: In Bearbeitung.
- Done: Implementierung abgeschlossen; sagt noch nichts über den Review aus.

Review:
- Not Reviewed: Noch keine Prüfung durchgeführt.
- In Review: Prüfung läuft.
- Passed: Tatsächlich geprüft; Anforderung erfüllt.
- Changes Required: Prüfung hat Korrekturbedarf ergeben.

Andere Zwischenstände bei Bedarf klar benennen; keine künstlichen Häkchen setzen.
-->

---

## 🔎 REVIEW NOTES

Kurze Notizen **nur dann ergänzen, wenn tatsächlich eine Prüfung stattgefunden hat**. Keine leeren Review-Protokolle für jede Anforderung nötig.

Geprüft am 2026-12-17. Die Test-IDs verweisen auf [PROJECT_TESTING.md](PROJECT_TESTING.md).

| Requirements | Prüfgrundlage |
| ------------ | ------------- |
| FR001–FR004 | Solution, EF-Konfiguration, DI-Scopes, Entity-Beziehungen und Fluent API geprüft. Lokales EF-Tool, Modell-/Migrationsabgleich, isolierter Start und Persistenz über T001, T002, T018 und T024. |
| FR005–FR008 | T004–T014 für Produktverwaltung, Filter, Löschschutz, Bestellberechnung und DTO-Antworten. |
| FR009 | T015 prüft leere und gefüllte UTC-Tage, Bestseller und die tatsächlich ausgeführten SQL-Aggregationen. |
| FR010–FR011 | T010, T012, T016 und T017 für automatische DTO-Validierung, Fehlerantworten und kontrollierten Datenbankfehler. |
| FR012–FR014 | T003 und Quellprüfung für OpenAPI, Scalar, Ordner und Namespaces, Gruppen-Erweiterungen, Tags und GUID-Constraints. |
| FE001 | T019–T023 in Chrome mit laufender API und isolierter DB. T027 bleibt Kats persönliche Abnahme. |

<!--
BEISPIELSTRUKTUR (kein echtes Review-Ergebnis):

### [ID]
- Geprüft: [Code / Verhalten / Tests / Anforderungen]
- Ergebnis: [Beobachtungen und Nachweise]
- Korrekturen / Follow-up: [Was ist noch offen?]

Falls die Prüfung Probleme findet, den Review nicht als Passed markieren.
Falls konkrete Testfälle in PROJECT_TESTING.md den Review belegen, bei Bedarf ihre IDs angeben – keine Testergebnisse doppelt dokumentieren.
Nach einer Korrektur erneut prüfen, bevor Passed eingetragen wird.
-->

---

## 🧭 KAT-REGELN FÜR REQUIREMENTS

- **Implementation ≠ Review.** Fertig programmiert ist nicht automatisch erfolgreich geprüft.
- **Nur belegte Ergebnisse eintragen.** Keine bestandenen Tests oder Reviews behaupten, die nicht durchgeführt wurden.
- **Requirements originalgetreu halten.** Die Datei beschreibt _was_, nicht die ausführliche Schrittfolge zur Umsetzung.
- **Keine doppelte Projektpflege.** Entwicklungsschritte gehören in `PROJECT_BUILD_GUIDE.md`; der aktuelle Wiedereinstiegsstand in `PROJECT_STATE.md`.
- **Kompakt bleiben.** Akzeptanzkriterien, Testdetails oder weitere Abschnitte nur ergänzen, wenn das Projekt sie wirklich braucht.
- **Keine zusätzlichen Agentenregeln.** Zuständigkeiten und Schreibrechte regelt `AGENTS.md`.

---

> 👻 Part of **KAT · DEV TOOLS** · katcoded.de
> See `DEV_TOOLS_README.md` for information about this toolkit.
