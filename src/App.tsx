import { useState } from "react";
import Shop from "./components/Shop";
import Inventory from "./components/Inventory";
import Orders from "./components/Orders";
import Reports from "./components/Reports";
import "./App.css";

// Union aus vier erlaubten Namen. TypeScript fängt Tippfehler in der Navigation ab.
type Page = "Shop" | "Inventory" | "Orders" | "Reports";

const pages: Page[] = [
  "Shop",
  "Inventory",
  "Orders",
  "Reports",
];

export default function App() {
  // State merkt sich die offene Ansicht. setPage stößt einen neuen Render an.
  const [page, setPage] = useState<Page>("Shop");

  return (
    <div className="app-shell kat-ui" data-kat-theme="cozy">
      <header className="shop-header">
        <div>
          <span className="eyebrow">
            A little shop in the world of EAvA
          </span>

          <h1>Ploepp's Curiosities</h1>
          <p>Odd treasures. Questionable origins. Lovely service.</p>
        </div>

        {/* map baut aus jedem Seitennamen einen Button. key hält die Einträge für React auseinander. */}
        <nav aria-label="Main navigation">
          {pages.map((item) => (
            <button
              key={item}
              className={page === item ? "active" : ""}
              aria-current={page === item ? "page" : undefined}
              onClick={() => setPage(item)}
            >
              {item}
            </button>
          ))}
        </nav>
      </header>

      {/* && rendert nur die gewählte Ansicht. Beim Wechsel wird die alte Komponente mit ihrem lokalen State abgehängt. */}
      <main>
        {page === "Shop" && <Shop />}
        {page === "Inventory" && <Inventory />}
        {page === "Orders" && <Orders />}
        {page === "Reports" && <Reports />}
      </main>

      <footer>
        Ploepp's Curiosities · Made by KATCODED · WBS Module Project
      </footer>
    </div>
  );
}
