namespace PloeppsApi.Dtos.Products;

// Antwortformular für Plöpp. Die Rückverweise auf Bestellpositionen bleiben in der Entity.
public record ProductResponseDto(
    Guid Id,
    string Name,
    string Description,
    string Category,
    decimal Price
);