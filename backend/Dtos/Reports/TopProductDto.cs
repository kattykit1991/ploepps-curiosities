namespace PloeppsApi.Dtos.Reports;

// KAT: One of the best-selling products of the day.
public record TopProductDto(
    Guid ProductId,
    string ProductName,
    int Quantity
);
