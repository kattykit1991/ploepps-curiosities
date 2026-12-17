namespace PloeppsApi.Dtos.Orders;

// Der ganze Beleg für Plöpp. Die einzelnen Positionen liegen als Liste in Items.
public record OrderResponseDto(
    Guid Id,
    DateTimeOffset CreatedAt,
    decimal TotalAmount,
    List<OrderItemResponseDto> Items
);
