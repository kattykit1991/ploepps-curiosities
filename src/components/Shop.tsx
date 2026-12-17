import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { productsApi, ordersApi } from "../api/client";
import type { Product, ProductFilters } from "../types";
import {
  errorMessage,
  formatPrice,
  productImage,
} from "../utils/format";

// Ein Warenkorbeintrag hält das Produkt für die Anzeige und die Stückzahl daneben.
interface CartItem {
  product: Product;
  quantity: number;
}

export default function Shop() {
  // =========================
  // 1. WAS LIEGT IM REGAL?
  // =========================
  // useState liefert Wert und Setter. Nach einem Setter zeichnet React mit den neuen Werten.
  const [products, setProducts] = useState<Product[]>([]);
  const [filters, setFilters] = useState<ProductFilters>({});
  const [cart, setCart] = useState<CartItem[]>([]);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(true);
  const [ordering, setOrdering] = useState(false);

  // Beim Einhängen der Shop-Ansicht einmal die Produkte holen. [] hängt den Effect an die Komponente, nicht an Eingaben.
  useEffect(() => {
    productsApi.getAll()
      .then(setProducts)
      .catch((err) => setError(errorMessage(err)))
      .finally(() => setLoading(false));
  }, []);

  async function search(event: FormEvent) {
    // Das Formular bleibt in React. Der Browser soll beim Abschicken nicht die Seite neu laden.
    event.preventDefault();
    setError("");
    setLoading(true);

    try {
      // Filter aus dem Formular gehen zu Floof. Erst die Antwort ersetzt die angezeigte Liste.
      setProducts(await productsApi.getAll(filters));
    } catch (err) {
      setError(errorMessage(err));
    } finally {
      setLoading(false);
    }
  }

  // =========================
  // 2. KORB PACKEN
  // =========================
  // product steckt für Name und geschätzten Preis im Korb. Mengen gehen von 1 bis 1000.
  function addToCart(product: Product) {
    setMessage("");

    // Funktionaler Setter nimmt den zuletzt verfügbaren Korb. So zählt ein weiterer Klick auf dem aktuellen Stand weiter.
    setCart((current) => {
      const existing = current.find(
        (item) => item.product.id === product.id,
      );

      // map ersetzt die eine Zeile und lässt die anderen in Ruhe. Der Korb bekommt ein neues Array.
      if (existing) {
        return current.map((item) =>
          item.product.id === product.id
            ? {
                ...item,
                quantity: Math.min(item.quantity + 1, 1000),
              }
            : item,
        );
      }

      // ...current kopiert die bisherigen Einträge in den neuen Korb und hängt die Kuriosität hinten an.
      return [...current, { product, quantity: 1 }];
    });
  }

  // +1 oder -1 betrifft nur diese ID. filter räumt anschließend Positionen mit null Stück weg. 🧹
  function changeQuantity(id: string, change: number) {
    setCart((current) =>
      current
        .map((item) =>
          item.product.id === id
            ? {
                ...item,
                quantity: Math.min(
                  item.quantity + change,
                  1000,
                ),
              }
            : item,
        )
        .filter((item) => item.quantity > 0),
    );
  }

  // reduce startet bei 0 und addiert pro Zeile Preis × Menge. Das ist Plöpps Schätzung für die Anzeige.
  const total = cart.reduce(
    (sum, item) =>
      sum + item.product.price * item.quantity,
    0,
  );

  // =========================
  // 3. BESTELLEN BEI FLOOF
  // =========================
  async function checkout() {
    setError("");
    setMessage("");
    setOrdering(true);

    try {
      // map faltet den Korb zum Bestellformular zusammen. Zum Server gehen pro Zeile nur ID und Menge.
      const order = await ordersApi.create(
        cart.map((item) => ({
          productId: item.product.id,
          quantity: item.quantity,
        })),
      );

      // Erst nach Erfolg den Korb leeren. Die Bestätigung zeigt den Betrag aus dem gespeicherten Beleg.
      setCart([]);
      setMessage(
        `Thank you! Your order total is ${formatPrice(
          order.totalAmount,
        )}.`,
      );
    } catch (err) {
      setError(errorMessage(err));
    } finally {
      // Ob Erfolg oder Fehler: Controls wieder freigeben. Bei Fehler bleibt der Korb zum Korrigieren da.
      setOrdering(false);
    }
  }

  return (
    <section>
      <h2>Explore our curiosities</h2>
      <p>Perfectly questionable treasures for everyone.</p>

      {/* Kontrollierte Inputs lesen aus filters. onChange kopiert den Rest und ersetzt nur das bearbeitete Feld. */}
      <form className="filter-bar" onSubmit={search}>
        <input
          aria-label="Search products"
          placeholder="Find a curiosity..."
          value={filters.q ?? ""}
          onChange={(e) =>
            setFilters({ ...filters, q: e.target.value })
          }
        />

        <input
          aria-label="Category"
          placeholder="Category"
          value={filters.category ?? ""}
          onChange={(e) =>
            setFilters({
              ...filters,
              category: e.target.value,
            })
          }
        />

        <input
          aria-label="Minimum price"
          type="number"
          min="0"
          step="0.01"
          placeholder="Min price"
          value={filters.minPrice ?? ""}
          onChange={(e) =>
            setFilters({
              ...filters,
              minPrice: e.target.value,
            })
          }
        />

        <input
          aria-label="Maximum price"
          type="number"
          min="0"
          step="0.01"
          placeholder="Max price"
          value={filters.maxPrice ?? ""}
          onChange={(e) =>
            setFilters({
              ...filters,
              maxPrice: e.target.value,
            })
          }
        />

        <button type="submit">Search</button>
      </form>

      {error && <p className="error" role="alert">{error}</p>}
      {message && <p className="success" role="status">{message}</p>}

      <div className="shop-layout">
        <div className="product-grid">
          {loading && <p>Loading curiosities...</p>}

          {!loading && products.length === 0 && (
            <p>No curiosities found.</p>
          )}

          {/* Dieselbe Produkt-ID bleibt Reacts key, auch wenn ein Filter die Liste umsortiert. */}
          {products.map((product) => (
            <article className="product-card" key={product.id}>
              <img
                src={productImage(product.name)}
                alt={product.name}
              />

              <span className="badge">{product.category}</span>
              <h3>{product.name}</h3>
              <p>{product.description}</p>

              <div className="card-footer">
                <strong>{formatPrice(product.price)}</strong>
                <button
                  disabled={ordering}
                  onClick={() => addToCart(product)}
                >
                  Add to basket
                </button>
              </div>
            </article>
          ))}
        </div>

        <aside className="panel basket">
          <h2>Your basket</h2>

          {cart.length === 0 && (
            <p>Nothing suspicious in here yet.</p>
          )}

          {cart.map((item) => (
            <div className="basket-item" key={item.product.id}>
              <strong>{item.product.name}</strong>

              <div className="quantity-controls">
                <button
                  disabled={ordering}
                  onClick={() =>
                    changeQuantity(item.product.id, -1)
                  }
                >
                  -
                </button>

                <span>{item.quantity}</span>

                <button
                  disabled={ordering}
                  onClick={() =>
                    changeQuantity(item.product.id, 1)
                  }
                >
                  +
                </button>
              </div>

              <span>
                {formatPrice(
                  item.product.price * item.quantity,
                )}
              </span>
            </div>
          ))}

          <hr />
          <p>Estimated total: <strong>{formatPrice(total)}</strong></p>

          <button
            disabled={cart.length === 0 || ordering}
            onClick={checkout}
          >
            {ordering ? "Ordering..." : "Place order"}
          </button>
        </aside>
      </div>
    </section>
  );
}
