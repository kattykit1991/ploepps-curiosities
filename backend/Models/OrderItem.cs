namespace PloeppsApi.Models;

public class OrderItem
{
    // Unique identifier of the order item
    public Guid Id { get; set; } = Guid.NewGuid();

    // Foreign key and navigation property for the order
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    // Foreign key and navigation property for the product
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    // Purchased quantity and price at the time of purchase
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    // Calculated total for this order item
    public decimal LineTotal { get; set; }
}