namespace PloeppsApi.Models;

// Der Kopf eines Belegs. Die einzelnen Kuriositäten hängen in Items darunter.
public class Order
{
    // Unique identifier of the order
    public Guid Id { get; set; } = Guid.NewGuid();

    // Date and time of the purchase
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow; // UTC als gemeinsame Uhr fürs Lager und die Reports.

    // Total price of the entire order
    public decimal TotalAmount { get; set; } // Nibbs addiert beim Kauf die Positionssummen.

    // All items belonging to this order
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}