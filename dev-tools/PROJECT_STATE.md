# 🎮 PROJECT STATE

<!-- KAT · DEV TOOLS | Vorlagen-Release: v1.0.0 | 2026-11-03 -->

> Mein Savegame für dieses Projekt.
> Wenn ich nach einer Pause zurückkomme, soll ich hier schnell sehen:
> **Wo bin ich? Was funktioniert schon? Was ist offen? Was kommt als Nächstes?**

---

## 🎯 CURRENT GOAL

**Woran arbeite ich gerade?**

<!--
Das aktuelle Ziel / die aktuelle Stage.
Nicht die komplette Projektvision – dafür gibt es PROJECT_START.md.
-->

- Establish the backend foundation.
- Implement the data models and configure EF Core with SQLite.
- Complete the WBS module project by 2026-12-18.

---

## 📍 CURRENT STATE

**Was funktioniert bereits? Was ist nachweislich fertig oder getestet?**

<!--
Darf ausführlich sein. Genau das macht den Savepoint später nützlich.

Beschreibe den relevanten Projektstand, nicht jede einzelne Implementierungszeile.
Konkrete technische Details nur dann hier festhalten, wenn sie für das Verständnis
des aktuellen Zustands wirklich wichtig sind.
-->

Last updated: 2026-12-14

- Project created using kat-create.
- React, TypeScript and Vite frontend initialized.
- CUTE_COZY design foundation selected.
- Frontend successfully started using `npm run dev`.
- ASP.NET Core Minimal API project created in `backend/`.
- Backend successfully started on port 5090.
- Default Hello World response verified in the browser.
- Project requirements documented.
- Frontend and backend are not connected yet.
- Database, entities, services and custom endpoints are not implemented yet.

---

## ➡️ NEXT STEP

**Was mache ich als Nächstes?**

<!--
Möglichst konkret, damit Future-Kat nicht erst wieder herausfinden muss,
wo sie anfangen wollte.
-->

- Create the ASP.NET Core solution and add the existing backend project.
- Install the required EF Core packages and local CLI tools.
- Implement Product, Order and OrderItem entities.

---

## 🐛 KNOWN PROBLEMS

**Was funktioniert noch nicht richtig oder verhält sich komisch?**

<!--
Nur bekannte, aktuell relevante Probleme.
Technische Mikrodetails dürfen direkt im Code kommentiert oder – wenn sie nur
zwischengespeichert werden sollen – in NOTES.md geparkt werden.
-->

- No known technical issues at the current stage.
- The deadline was moved to 2026-12-18, reducing the available development time.

---

## 🐇 PARKED SIDEQUESTS

**Was möchte ich vielleicht machen, aber NICHT jetzt?**

<!--
Hier dürfen die „OH UND MAN KÖNNTE NOCH—“-Blerps sicher geparkt werden,
ohne den aktuellen Build zu entführen.
-->

- None.
- Additional features are outside the project scope.

---

## 🧹 CLEANUP LATER

**Was funktioniert, sollte aber später noch aufgeräumt oder verbessert werden?**

<!--
Kein Grund, den aktuellen Flow zu unterbrechen.
Hier landet technischer oder struktureller Cleanup, der gerade nicht wichtig genug ist.
-->

- None at the current stage.

---

## 🧠 IMPORTANT CONTEXT

**Was darf Future-Kat beim Wiedereinstieg auf keinen Fall vergessen?**

<!--
Entscheidungen, wichtige Zusammenhänge oder Kontext, der nicht offensichtlich
aus dem aktuellen Code hervorgeht.

Nicht jedes technische Detail konservieren:
- Gehört es direkt zu einer Codestelle? → eher Code-Kommentar.
- Ist es ein loser Brainblerps? → eher NOTES.md.
- Ist es wichtig, um den aktuellen Projektstand richtig zu verstehen? → hier.
-->

- Project: Ploepp's Curiosities.
- WBS Software Engineering module project.
- Based on Module Project I: Restaurant Orders.
- Custom project theme approved by Renke.
- Mandatory requirements are documented in PROJECT_REQUIREMENTS.md.
- Individual project.
- Application language: English.
- Frontend: React, TypeScript and Vite.
- Backend: C# and ASP.NET Core Minimal API.
- Planned persistence: EF Core and SQLite.
- Frontend remains in the project root.
- Backend is located in `backend/`.
- Planned application areas: Shop, Inventory, Orders and Reports.
- No authentication or additional stretch goals.
- Deadline and project completion: 2026-12-18.

### Architecture mental model

- Ploepp: Frontend.
- Floof: API and endpoints.
- Nibbs: Services and business logic.
- Storage shelves: Database.

### Development approach

- Prioritize mandatory course requirements.
- Keep the implementation understandable and manageable.
- Avoid unnecessary features and documentation.
- Use minimal DEV TOOLS documentation.
- Maintain a README with actual setup and usage instructions.

---

<!--
KAT-REGELN FÜR PROJECT STATE

- PROJECT_STATE ist ein SAVEGAME, kein Tagebuch.
- Die Datei darf ausführlich sein, wenn das beim Wiedereinstieg hilft.
- Sie muss nicht nach jeder kleinen Änderung aktualisiert werden.
- Gute Savepoint-Momente sind z. B.:
  - vor einer längeren Pause
  - am Ende eines Arbeitstags
  - nach einem größeren Meilenstein
  - wenn sich Ziel oder Projektstand deutlich verändert haben
- Bestehende relevante Informationen bleiben erhalten; veraltete Informationen werden aktualisiert oder entfernt.
- Keine erfundenen Fortschritte: Nur festhalten, was wirklich umgesetzt, geprüft oder bewusst entschieden wurde.
- Ein Agent darf beim Formulieren/Aktualisieren helfen, aber Kat liefert bzw. bestätigt den tatsächlichen Projektkontext.
- Start mit EINER PROJECT_STATE.md. Keine zusätzlichen BUGS-, SIDEQUESTS-, CLEANUP- oder DECISIONS-Dateien erzeugen, solange dafür kein echter Bedarf entsteht.
-->

---

> 👻 Part of **KAT · DEV TOOLS** · katcoded.de
> See `DEV_TOOLS_README.md` for information about this toolkit.
