namespace PloeppsApi.Dtos.Orders;

// KAT: A compact overview for the order history.
public record OrderSummaryDto(
    Guid Id,
    DateTimeOffset CreatedAt,
    int ItemCount,
    decimal TotalAmount
);
