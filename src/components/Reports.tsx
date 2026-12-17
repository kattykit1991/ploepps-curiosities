import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { reportsApi } from "../api/client";
import type { DailyReport } from "../types";
import {
  errorMessage,
  formatPrice,
  today,
} from "../utils/format";

export default function Reports() {
  // today als Funktion ist der Initializer. Beim Start wählt React den heutigen UTC-Tag.
  const [date, setDate] = useState(today);
  const [report, setReport] = useState<DailyReport | null>(null);
  const [error, setError] = useState("");

  // Den Startbericht beim Einhängen laden. Ein neues Datum im Input allein schickt keinen Request.
  useEffect(() => {
    reportsApi.getDaily(today())
      .then(setReport)
      .catch((err) => setError(errorMessage(err)));
  }, []);

  // =========================
  // 1. TAGESZETTEL HOLEN
  // =========================
  async function loadReport(event: FormEvent) {
    // Formular-Reload weg. Das Datum aus dem State geht als Query-Parameter zu Floof.
    event.preventDefault();
    setError("");

    try {
      setReport(await reportsApi.getDaily(date));
    } catch (err) {
      // Bei einem Fehler den alten Bericht aus der Ansicht nehmen, damit nichts vom falschen Tag stehen bleibt.
      setReport(null);
      setError(errorMessage(err));
    }
  }

  return (
    <section>
      <h2>Daily sales report</h2>
      <p>Nibbs' official accounting corner. UTC dates.</p>

      <form className="filter-bar" onSubmit={loadReport}>
        <input
          aria-label="Report date"
          required
          type="date"
          value={date}
          onChange={(e) => setDate(e.target.value)}
        />

        <button type="submit">Load report</button>
      </form>

      {error && <p className="error" role="alert">{error}</p>}

      {/* Erst mit einer Antwort rendern. Ein leerer Tag ist auch ein Bericht mit echten Nullen. */}
      {report && (
        <>
          <h3>Report for {report.date}</h3>

          <div className="stats-grid">
            <article className="panel stat">
              <span>Orders</span>
              <strong>{report.orderCount}</strong>
            </article>

            <article className="panel stat">
              <span>Total revenue</span>
              <strong>{formatPrice(report.totalRevenue)}</strong>
            </article>
          </div>

          <div className="panel">
            <h3>Top 3 curiosities</h3>

            {report.topProducts.length === 0 && (
              <p>No sales on this day.</p>
            )}

            {/* Die Reihenfolge kommt aus der Datenbank. index + 1 macht aus dem Array-Index einen sichtbaren Rang. */}
            {report.topProducts.map((product, index) => (
              <div className="receipt-row" key={product.productId}>
                <strong>
                  #{index + 1} {product.productName}
                </strong>
                <p>{product.quantity} sold</p>
              </div>
            ))}
          </div>
        </>
      )}
    </section>
  );
}
