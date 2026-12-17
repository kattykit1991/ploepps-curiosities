// Diese Formen sind Plöpps Zettel fürs Typechecking. Im Browser bleiben normale JavaScript-Objekte übrig.

export interface Product {
  id: string;
  name: string;
  description: string;
  category: string;
  price: number;
}

// Omit übernimmt alle Produktfelder außer id. Beim Erstellen vergibt das Lager die ID.
export type ProductInput = Omit<Product, "id">;

// ? heißt optional. Preise im Suchformular bleiben Strings, bis ASP.NET die Query liest.
export interface ProductFilters {
  q?: string;
  category?: string;
  minPrice?: string;
  maxPrice?: string;
}

// Bestellformular schickt nur eine Produkt-ID und eine Menge pro Zeile.
export interface CreateOrderItem {
  productId: string;
  quantity: number;
}

// Auf dem Beleg kommen die beim Kauf gespeicherten Beträge zurück.
export interface OrderItem {
  productId: string;
  productName: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
}

// Kleine Vorschau fürs Archiv. itemCount zählt Stücke über alle Positionen.
export interface OrderSummary {
  id: string;
  createdAt: string;
  itemCount: number;
  totalAmount: number;
}

// Kompletter Beleg mit Positionen. Zeit kommt aus JSON als String, kein Date-Objekt.
export interface Order {
  id: string;
  createdAt: string;
  totalAmount: number;
  items: OrderItem[];
}

// Ein Platz auf dem Tageszettel mit verkaufter Stückzahl.
export interface TopProduct {
  productId: string;
  productName: string;
  quantity: number;
}

// Antwort für einen UTC-Tag. topProducts kann leer sein.
export interface DailyReport {
  date: string;
  orderCount: number;
  totalRevenue: number;
  topProducts: TopProduct[];
}

// Floofs Fehlerzettel. ValidationProblem hängt unter errors pro Feld ein Array mit Meldungen an.
export interface ProblemDetails {
  title?: string;
  status?: number;
  detail?: string;
  errors?: Record<string, string[]>;
}
