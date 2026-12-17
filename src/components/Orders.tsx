import { useEffect, useState } from "react";
import { ordersApi } from "../api/client";
import type { Order, OrderSummary } from "../types";
import {
  errorMessage,
  formatDate,
  formatPrice,
} from "../utils/format";

export default function Orders() {
  const [orders, setOrders] = useState<OrderSummary[]>([]);
  // Die Liste enthält Kurzbelege. Der separat geladene vollständige Beleg ist anfangs null.
  const [selected, setSelected] = useState<Order | null>(null);
  const [error, setError] = useState("");

  // Beim Öffnen die Historie anfragen. Der Effect startet von allein, die Belege brauchen einen Klick.
  useEffect(() => {
    ordersApi.getAll()
      .then(setOrders)
      .catch((err) => setError(errorMessage(err)));
  }, []);

  // Den vollständigen Beleg per ID holen. setSelected lässt die Detailspalte mit den neuen Daten rendern.
  async function openReceipt(id: string) {
    setError("");

    try {
      setSelected(await ordersApi.getById(id));
    } catch (err) {
      setError(errorMessage(err));
    }
  }

  return (
    <section>
      <h2>Order history</h2>
      <p>Every questionable purchase, carefully documented.</p>

      {error && <p className="error" role="alert">{error}</p>}

      <div className="management-layout">
        <div className="panel">
          {orders.length === 0 && <p>No orders yet.</p>}

          {orders.map((order) => (
            <article className="order-row" key={order.id}>
              <strong>Order #{order.id.slice(0, 8)}</strong>
              <p>{formatDate(order.createdAt)}</p>
              <p>
                {order.itemCount} items · {formatPrice(order.totalAmount)}
              </p>

              <button onClick={() => openReceipt(order.id)}>
                View receipt
              </button>
            </article>
          ))}
        </div>

        <div className="panel">
          <h3>Receipt</h3>

          {!selected && <p>Select an order to view its receipt.</p>}

          {selected && (
            <>
              <p>Order #{selected.id.slice(0, 8)}</p>
              <p>{formatDate(selected.createdAt)}</p>

              {/* Die Produkt-ID kann in einer Bestellung mehrfach auftauchen. Der Index ergänzt hier den key pro Zeile. */}
              {selected.items.map((item, index) => (
                <div
                  className="receipt-row"
                  key={`${item.productId}-${index}`}
                >
                  <strong>{item.productName}</strong>
                  {/* Mengen und historische Beträge kommen fertig aus dem Beleg von Floof. */}
                  <p>
                    {item.quantity} × {formatPrice(item.unitPrice)}
                    {" = "}
                    {formatPrice(item.lineTotal)}
                  </p>
                </div>
              ))}

              <hr />

              <h3>Total: {formatPrice(selected.totalAmount)}</h3>
            </>
          )}
        </div>
      </div>
    </section>
  );
}
