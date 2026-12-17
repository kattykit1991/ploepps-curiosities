namespace PloeppsApi.Dtos.Orders;

// Die Vorschau fürs Bestellarchiv. ItemCount zählt gekaufte Stücke, auch mehrere vom selben Produkt.
public record OrderSummaryDto(
    Guid Id,
    DateTimeOffset CreatedAt,
    int ItemCount,
    decimal TotalAmount
);
