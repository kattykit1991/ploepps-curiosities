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
| FR001 | Create an ASP.NET Core solution and a Minimal API project.                                                                                       | In Progress    | Not Reviewed |
| FR002 | Configure EF Core with SQLite, ApplicationDbContext, local EF CLI tools and scoped services.                                                     | Open           | Not Reviewed |
| FR003 | Implement Product, Order and OrderItem entities with relationships and Fluent API configuration.                                                 | Open           | Not Reviewed |
| FR004 | Create and apply an initial migration. Apply migrations and seed 8–12 products in Development when the database is empty.                        | Open           | Not Reviewed |
| FR005 | Implement product CRUD endpoints with appropriate HTTP status codes and a Location header for newly created products.                            | Open           | Not Reviewed |
| FR006 | Support optional product filtering by name, category, minimum price and maximum price.                                                           | Open           | Not Reviewed |
| FR007 | Create orders, validate product references, calculate prices server-side and persist orders and order items together.                            | Open           | Not Reviewed |
| FR008 | Provide order summaries and individual order details using DTO projections.                                                                      | Open           | Not Reviewed |
| FR009 | Provide a daily report containing order count, total revenue and the three most sold products by quantity. Perform aggregation in the database.  | Open           | Not Reviewed |
| FR010 | Use request and response DTOs, DataAnnotations and automatic request validation. Return ValidationProblem responses for invalid requests.        | Open           | Not Reviewed |
| FR011 | Implement global exception handling with ProblemDetails and without exposing stack traces.                                                       | Open           | Not Reviewed |
| FR012 | Provide OpenAPI documentation and Scalar in Development. Document endpoint names, summaries and possible responses.                              | Open           | Not Reviewed |
| FR013 | Use a consistent backend folder structure with Endpoints, Dtos, Models, Services, Data and Errors, including migrations and matching namespaces. | Open           | Not Reviewed |
| FR014 | Organize endpoints into product, order and report route groups using extension methods, tags and GUID route constraints.                         | Open           | Not Reviewed |
| FE001 | Implement a React frontend connected to the ASP.NET Core API, including product CRUD, order creation, order views and daily reports.             | In Progress    | Not Reviewed |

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
