namespace PloeppsApi.Dtos.Orders;

// Eine Zeile im Antwortformular: Menge, damaliger Stückpreis und Rechnung für genau diese Zeile.
public record OrderItemResponseDto(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal
);
