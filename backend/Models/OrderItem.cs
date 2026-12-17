namespace PloeppsApi.Models;

// Eine Rechnungszeile verbindet genau eine Bestellung mit einem Produkt.
public class OrderItem
{
    // Unique identifier of the order item
    public Guid Id { get; set; } = Guid.NewGuid();

    // Foreign key and navigation property for the order
    public Guid OrderId { get; set; } // Foreign Key ist die ID im Lager.
    public Order Order { get; set; } = null!; // Navigation zum Objekt. null! beruhigt den Compiler, lädt aber keine Beziehung.

    // Foreign key and navigation property for the product
    public Guid ProductId { get; set; } // Das Produkt darf in mehreren Bestellungen auftauchen.
    public Product Product { get; set; } = null!;

    // Purchased quantity and price at the time of purchase
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; } // Preis pro Stück beim Kauf bleibt auf dem Beleg.

    // Calculated total for this order item
    public decimal LineTotal { get; set; } // Menge × damaliger Stückpreis.
}