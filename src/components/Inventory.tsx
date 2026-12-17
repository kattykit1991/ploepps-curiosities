import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { productsApi } from "../api/client";
import type { Product } from "../types";
import {
  errorMessage,
  formatPrice,
  productImage,
} from "../utils/format";

// Leeres Formular als Startpunkt. Input-Werte bleiben Strings, auch beim leeren Preisfeld.
const emptyForm = {
  name: "",
  description: "",
  category: "",
  price: "",
};

export default function Inventory() {
  const [products, setProducts] = useState<Product[]>([]);
  const [form, setForm] = useState(emptyForm);
  // null heißt „neu“. Mit einer ID sind dieselben Felder im Bearbeitungsmodus.
  const [editingId, setEditingId] = useState<string | null>(null);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);

  // Beim Öffnen die Bestandsliste von Floof abholen.
  useEffect(() => {
    productsApi.getAll()
      .then(setProducts)
      .catch((err) => setError(errorMessage(err)));
  }, []);

  function resetForm() {
    setForm(emptyForm);
    setEditingId(null);
  }

  // Die angeklickte Kuriosität ins Formular kopieren. Der Preis wird wieder Text für das Eingabefeld.
  function edit(product: Product) {
    setEditingId(product.id);
    setForm({
      name: product.name,
      description: product.description,
      category: product.category,
      price: String(product.price),
    });
    setMessage("");
    setError("");
  }

  // =========================
  // 1. FORMULAR SPEICHERN
  // =========================
  async function save(event: FormEvent) {
    // Der Submit bleibt auf der Seite. busy hält die Aktionsbuttons während des Requests an.
    event.preventDefault();
    setBusy(true);
    setError("");
    setMessage("");

    // Für das JSON-Formular übernimmt ...form alle Felder. Den Preis schicken wir als Zahl.
    const input = {
      ...form,
      price: Number(form.price),
    };

    try {
      // ID da? Dann PUT auf dieses Produkt. Sonst POST für ein neues.
      if (editingId) {
        await productsApi.update(editingId, input);
      } else {
        await productsApi.create(input);
      }

      // Erst nach der Bestätigung Formular leeren und den tatsächlichen Bestand neu laden.
      resetForm();
      setProducts(await productsApi.getAll());
      setMessage("Curiosity saved successfully.");
    } catch (err) {
      setError(errorMessage(err));
    } finally {
      setBusy(false);
    }
  }

  // =========================
  // 2. AUS DEM REGAL NEHMEN
  // =========================
  async function remove(product: Product) {
    // Das native Fenster fragt vor dem Delete nach. Bei Cancel bleibt alles wie es ist.
    if (!window.confirm(`Delete "${product.name}"?`)) {
      return;
    }

    setBusy(true);
    setError("");
    setMessage("");

    try {
      await productsApi.remove(product.id);

      // Wurde die gerade bearbeitete Zeile gelöscht? Dann gehören auch ihre Daten aus dem Formular.
      if (editingId === product.id) {
        resetForm();
      }

      setProducts(await productsApi.getAll());
      setMessage("Curiosity removed.");
    } catch (err) {
      setError(errorMessage(err));
    } finally {
      setBusy(false);
    }
  }

  return (
    <section>
      <h2>Nibbs' inventory</h2>
      <p>Manage the contents of our suspicious warehouse.</p>

      {error && <p className="error" role="alert">{error}</p>}
      {message && <p className="success" role="status">{message}</p>}

      <div className="management-layout">
        <form className="panel product-form" onSubmit={save}>
          <h3>
            {editingId ? "Edit curiosity" : "New curiosity"}
          </h3>

          {/* HTML prüft Pflichtfelder/Längen vor dem Submit. Die API prüft beim Speichern noch mal selbst. */}
          <label>
            Name
            <input
              required
              maxLength={100}
              value={form.name}
              onChange={(e) =>
                setForm({ ...form, name: e.target.value })
              }
            />
          </label>

          <label>
            Description
            <textarea
              maxLength={500}
              value={form.description}
              onChange={(e) =>
                setForm({
                  ...form,
                  description: e.target.value,
                })
              }
            />
          </label>

          <label>
            Category
            <input
              required
              maxLength={50}
              value={form.category}
              onChange={(e) =>
                setForm({ ...form, category: e.target.value })
              }
            />
          </label>

          <label>
            Price
            {/* min, max und step geben dem Browser Bereich und Cent-Schritte fürs Preisfeld vor. */}
            <input
              required
              type="number"
              min="0.01"
              max="1000000"
              step="0.01"
              value={form.price}
              onChange={(e) =>
                setForm({ ...form, price: e.target.value })
              }
            />
          </label>

          <button disabled={busy} type="submit">
            {editingId ? "Save changes" : "Create curiosity"}
          </button>

          {editingId && (
            <button
              type="button"
              disabled={busy}
              onClick={resetForm}
            >
              Cancel
            </button>
          )}
        </form>

        <div className="panel inventory-list">
          {products.map((product) => (
            <article className="inventory-row" key={product.id}>
              <img
                src={productImage(product.name)}
                alt=""
              />

              <div>
                <strong>{product.name}</strong>
                <p>
                  {product.category} · {formatPrice(product.price)}
                </p>
              </div>

              <div className="row-actions">
                <button
                  disabled={busy}
                  onClick={() => edit(product)}
                >
                  Edit
                </button>

                <button
                  className="danger"
                  disabled={busy}
                  onClick={() => remove(product)}
                >
                  Delete
                </button>
              </div>
            </article>
          ))}
        </div>
      </div>
    </section>
  );
}
