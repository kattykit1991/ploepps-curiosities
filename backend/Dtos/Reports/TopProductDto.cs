namespace PloeppsApi.Dtos.Reports;

// Ein Bestseller auf Nibbs’ Tageszettel. Quantity zählt alle verkauften Stücke dieser Kuriosität am Tag.
public record TopProductDto(
    Guid ProductId,
    string ProductName,
    int Quantity
);
