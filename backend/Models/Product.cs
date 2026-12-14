namespace PloeppsApi.Models;

public class Product
{
    // Unique identifier of the product
    public Guid Id { get; set; } = Guid.NewGuid();

    // Basic product information
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    // Current selling price
    public decimal Price { get; set; }

    // Navigation property for related order items
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}