namespace PloeppsApi.Models;

public class Order
{
    // Unique identifier of the order
    public Guid Id { get; set; } = Guid.NewGuid();

    // Date and time of the purchase
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Total price of the entire order
    public decimal TotalAmount { get; set; }

    // All items belonging to this order
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}