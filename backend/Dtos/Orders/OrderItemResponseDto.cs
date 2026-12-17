namespace PloeppsApi.Dtos.Orders;

// KAT: Represents one purchased product on the receipt.
public record OrderItemResponseDto(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal
);
