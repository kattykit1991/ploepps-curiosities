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

- **Shop** · Browse the illustrated catalogue, search and filter the shelves,
  fill your basket and see the confirmed total when you place an order.
- **Inventory** · Browse, create, edit and delete curiosities. Products on an
  existing receipt stay in the warehouse.
- **Orders** · Browse the order history and open full receipts with quantities,
  unit prices at the time of purchase and line totals.
- **Reports** · Pick a UTC date to see the order count, revenue and up to three
  bestselling curiosities by quantity.

### Meet the crew

- 🛍️ **Ploepp** – welcomes customers and represents the frontend.
- 📬 **Floof** – receives requests and represents the API.
- 📦 **Nibbs** – manages the inventory and represents the backend services.
- 🗄️ **The warehouse** – SQLite keeps products, orders and order items.

Ploepp sends JSON forms to Floof's Minimal API. Floof validates the forms and
passes them to Nibbs, who reads and writes data through EF Core. The basket is
an estimate. Orders send product IDs and quantities, and the API stores the
prices from the warehouse at the time of purchase. The daily report does its
counting, summing and bestseller grouping in SQLite.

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
- Entity Framework Core and SQLite
- OpenAPI and Scalar

<!--
Nur Technologien nennen, die im Projekt tatsächlich verwendet werden.
Keine geplanten Tools als bereits vorhandenen Tech-Stack ausgeben.
-->

---

## 🚀 Run locally

Use the **.NET 10 SDK** and **Node.js 24 with npm**. Open two terminals in the
project root.

### Terminal 1 – Backend

```bash
dotnet restore backend/PloeppsApi.csproj
dotnet run --project backend --launch-profile http
```

The HTTP profile starts the API at `http://localhost:5090` in Development.
On startup, EF Core applies pending migrations to `backend/ploepps.db`.
If the product table is empty, the first ten curiosities go on the shelves.
The database stays on disk between restarts.

Restore the pinned local EF CLI with `dotnet tool restore` if you want to run
`dotnet ef` commands yourself. Startup takes care of the database for the demo.

### Terminal 2 – Frontend

```bash
npm ci
npm run dev -- --strictPort
```

Open [the shop](http://localhost:5173). The API allows requests from
`localhost:5173` and `127.0.0.1:5173`. Set `VITE_API_URL` before starting
Vite if you run the API at a different address.

### API documentation

In Development, [Scalar](http://localhost:5090/scalar/v1) opens the interactive
API reference. The [OpenAPI document](http://localhost:5090/openapi/v1.json)
contains the grouped product, order and report operations.

### Build and lint

```bash
dotnet build PloeppsCuriosities.slnx
npm run build
npm run lint
```

<!--
Die Befehle an den echten Projekt-Stack anpassen.
Wenn das Projekt anders gestartet wird, diesen Abschnitt entsprechend ändern.
-->

---

## 📍 Status

The four application areas are implemented and have passed local API and
Chrome function checks. The WBS submission is due December 18, 2026.
Personal demo and submission review are pending.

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
> See the [DEV TOOLS README](dev-tools/DEV_TOOLS_README.md) for information about this toolkit.
