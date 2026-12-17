namespace PloeppsApi.Models;

// Entity = EF kann dieses Objekt als Datensatz laden und speichern. Die API hat dafür eigene DTOs.
public class Product
{
    // Unique identifier of the product
    public Guid Id { get; set; } = Guid.NewGuid(); // GUID wird schon beim Erstellen des Objekts vergeben.

    // Basic product information
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    // Current selling price
    public decimal Price { get; set; } // Der aktuelle Regalpreis. Bestellpositionen bekommen beim Kauf ihre eigene Kopie.

    // Navigation property for related order items
    // Navigation zurück zu Positionen. Die leere Liste am neuen Objekt lädt noch nichts aus dem Lager.
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}