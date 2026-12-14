# 🛍️ Ploepp's Curiosities

<!-- KAT · DEV TOOLS | Vorlagen-Release: v1.0.0 | 2026-11-03 -->

> A little curiosity shop filled with unusual treasures, questionable objects
> and mysterious discoveries from the world of EAvA.

---

## ✨ About

Ploepp's Curiosities is a fullstack learning project developed as part of
the Software Engineering course at WBS CODING SCHOOL.

Inspired by my own fantasy universe, EAvA, the application combines a
React frontend with an ASP.NET Core backend to create a small curiosity
shop and inventory management system.

The application is designed around four main areas:

- **Shop:** Browse, search, filter and order curiosities.
- **Inventory:** Create, edit and delete products.
- **Orders:** View orders and their details.
- **Reports:** View daily sales statistics.

### Meet the crew

- 🛍️ **Ploepp** – welcomes customers and represents the frontend.
- 📬 **Floof** – receives requests and represents the API.
- 📦 **Nibbs** – manages the inventory and represents the backend services.

<!--
Hier geht es um das Projekt selbst – nicht um den internen Entwicklungsstand.
Warum existiert es? Was macht es? Was ist die Kernidee?
-->

---

## 🛠️ Tech

### Frontend

- React
- TypeScript
- Vite
- KATCODED CUTE_COZY design foundation

### Backend

- C#
- .NET 10
- ASP.NET Core Minimal API

### Planned database integration

- Entity Framework Core
- SQLite

<!--
Nur Technologien nennen, die im Projekt tatsächlich verwendet werden.
Keine geplanten Tools als bereits vorhandenen Tech-Stack ausgeben.
-->

---

## 🚀 Run locally

Open two terminals in the project root.

### Terminal 1 – Frontend

```bash
npm install
npm run dev
```

Open the local URL displayed in the terminal.

### Terminal 2 – Backend

```bash
dotnet restore backend/PloeppsApi.csproj
dotnet run --project backend --urls http://localhost:5090
```

The backend is available at:

http://localhost:5090

<!--
Die Befehle an den echten Projekt-Stack anpassen.
Wenn das Projekt anders gestartet wird, diesen Abschnitt entsprechend ändern.
-->

---

## 📍 Status

🚧 In development – WBS fullstack learning project.

Project completion: December 18, 2026.

<!--
Beispiele:
- In development
- MVP complete
- Completed
- Learning project

Das hier ist NICHT PROJECT_STATE.md.
README-Status = verständlicher Überblick für Außenstehende.
PROJECT_STATE = internes Savegame für Kat.
-->

---

## 👩‍💻 Developer

Built by **Kat**.

Portfolio: [katcoded.de](https://katcoded.de)

<!-- Optional später ergänzen:
- Portfolio
- GitHub-Profil
- Live Demo
-->

---

<!--
KAT-REGELN FÜR PROJECT_README

- Während der Planungs-/Vorbereitungsphase heißt diese Datei PROJECT_README.md.
- Grund: Projektinitialisierungstools wie Vite können eine README.md erzeugen bzw. eine vorhandene README kollidieren lassen.
- Erst NACH der technischen Projektinitialisierung wird aus PROJECT_README.md die finale README.md.
- Vor dem Ersetzen einer vom Setup erzeugten README kurz prüfen, ob daraus projektrelevante Setup-Informationen übernommen werden müssen.
- Danach nur EINE finale README.md behalten. Keine parallele PROJECT_README.md als zweite Wahrheit.
- README ist für Außenstehende / öffentliche Projektinformationen.
- Interner Fortschritt und Wiedereinstieg gehören in PROJECT_STATE.md.
- Brainblerps und lose interne Notizen gehören in NOTES.md.
- Die README darf mit dem Projekt mitwachsen, soll aber keine interne Projektdokumentation duplizieren.
-->

---

> 👻 Part of **KAT · DEV TOOLS** · katcoded.de
> See `DEV_TOOLS_README.md` for information about this toolkit.
