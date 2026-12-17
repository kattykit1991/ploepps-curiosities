namespace PloeppsApi.Dtos.Orders;

// KAT: The complete receipt, including all purchased products.
public record OrderResponseDto(
    Guid Id,
    DateTimeOffset CreatedAt,
    decimal TotalAmount,
    List<OrderItemResponseDto> Items
);
