import type {
  Product,
  ProductInput,
  ProductFilters,
  CreateOrderItem,
  Order,
  OrderSummary,
  DailyReport,
  ProblemDetails,
} from "../types";

// Hier wohnt Floof. Vite liest VITE_API_URL beim Start bzw. Build ein. Ohne Angabe geht’s auf Port 5090.
const API_URL =
  import.meta.env.VITE_API_URL || "http://localhost:5090";

// =========================
// 1. EIN HTTP-HELFER FÜR ALLE
// =========================
// T steht für das erwartete Antwortformular. Das ist eine Typzusage, kein JSON-Validator.
async function request<T>(
  path: string,
  options: RequestInit = {},
): Promise<T> {
  const headers = new Headers(options.headers);

  // Beim Senden sagen wir Floof, dass im Body JSON steht. Ein GET braucht diesen Header hier nicht.
  if (options.body) {
    headers.set("Content-Type", "application/json");
  }

  // fetch schickt die Anfrage asynchron los. Netzwerkfehler werfen. HTTP 400 oder 500 ergeben erstmal eine Response.
  const response = await fetch(API_URL + path, {
    ...options,
    headers,
  });

  if (!response.ok) {
    // API-Fehler als JSON lesen. Falls unterwegs etwa HTML zurückkam, landen wir bei einem leeren Fehlerobjekt.
    const problem: ProblemDetails = await response
      .json()
      .catch(() => ({}));

    // errors hat pro Feld eine Liste. values nimmt die Listen, flat legt die Meldungen hintereinander.
    const validationErrors = Object.values(
      problem.errors ?? {},
    ).flat();

    // Erst konkrete Formularfehler, dann Details, Titel und zuletzt der HTTP-Code.
    throw new Error(
      validationErrors.join(" ") ||
        problem.detail ||
        problem.title ||
        `Request failed (${response.status})`,
    );
  }

  // 204 hat keinen Body. Würden wir hier JSON lesen, wäre sogar ein erfolgreiches Delete plötzlich ein Fehler.
  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

// =========================
// 2. PRODUKTE · SUCHEN UND VERWALTEN
// =========================
export const productsApi = {
  getAll(filters: ProductFilters = {}) {
    const params = new URLSearchParams();

    // Object.entries macht aus jedem Filter ein Paar. Leere Felder lassen wir aus der URL raus.
    for (const [key, value] of Object.entries(filters)) {
      if (value !== undefined && value.trim() !== "") {
        params.set(key, value);
      }
    }

    const query = params.toString();

    return request<Product[]>(
      "/products" + (query ? `?${query}` : ""),
    );
  },

  getById(id: string) {
    return request<Product>(`/products/${id}`);
  },

  create(product: ProductInput) {
    // JSON.stringify macht aus dem Formularobjekt den Text für den HTTP-Body.
    return request<Product>("/products", {
      method: "POST",
      body: JSON.stringify(product),
    });
  },

  update(id: string, product: ProductInput) {
    return request<Product>(`/products/${id}`, {
      method: "PUT",
      body: JSON.stringify(product),
    });
  },

  remove(id: string) {
    return request<void>(`/products/${id}`, {
      method: "DELETE",
    });
  },
};

// =========================
// 3. BESTELLFORMULAR UND BELEGE
// =========================
export const ordersApi = {
  getAll() {
    return request<OrderSummary[]>("/orders");
  },

  getById(id: string) {
    return request<Order>(`/orders/${id}`);
  },

  create(items: CreateOrderItem[]) {
    // Nur IDs und Mengen als Items schicken. Nibbs rechnet den Preis im Lager nach.
    return request<Order>("/orders", {
      method: "POST",
      body: JSON.stringify({ items }),
    });
  },
};

// 4. TAGESBERICHT · Datum als Query-Parameter zur API schicken.
export const reportsApi = {
  getDaily(date: string) {
    return request<DailyReport>(
      `/reports/daily?date=${encodeURIComponent(date)}`,
    );
  },
};
