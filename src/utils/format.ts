// =========================
// 1. ZAHLEN, DATUM UND FEHLER FÜR DIE ANZEIGE
// =========================

export function formatPrice(price: number): string {
  // Zwei Nachkommastellen als Text, auch wenn am Ende eine Null steht.
  return price.toFixed(2);
}

export function formatDate(date: string): string {
  // Der ISO-Zeitstempel vom Beleg wird im Format und der Zeitzone des Browsers angezeigt.
  return new Date(date).toLocaleString();
}

export function today(): string {
  // ISO nutzt UTC. Die ersten zehn Zeichen sind das YYYY-MM-DD fürs Datumsfeld.
  return new Date().toISOString().slice(0, 10);
}

export function errorMessage(error: unknown): string {
  // catch kann alles Mögliche bekommen. Erst hier steht fest, ob eine Error-Nachricht dran hängt.
  return error instanceof Error
    ? error.message
    : "Something unexpected happened.";
}

// =========================
// 2. WELCHES BILD KOMMT INS REGAL?
// =========================
// Ein Set ist praktisch für die Frage „Haben wir diesen Dateinamen?“
const productImages = new Set([
  "emotionally-unavailable-pebble",
  "jar-of-suspicious-fog",
  "key-to-something",
  "lone-sock-of-doom",
  "mushroom-with-questionable-intentions",
  "pocket-sized-thundercloud",
  "slightly-offended-aether-crystal",
  "sock-of-levitation",
  "spoon-of-mild-inconvenience",
  "unknown-object-047",
]);

export function productImage(name: string): string {
  // Aus „Unknown Object #047“ wird unknown-object-047: klein, Sonderzeichen zu Bindestrichen, Ränder aufräumen.
  const slug = name
    .toLowerCase()
    .replace(/[^a-z0-9]+/g, "-")
    .replace(/^-|-$/g, "");

  // Eigene Illustration falls vorhanden. Für neu angelegte Kuriositäten gibt’s die Mystery-Grafik.
  const filename = productImages.has(slug)
    ? slug
    : "mystery-product";

  return `/assets/products/${filename}.webp`;
}
