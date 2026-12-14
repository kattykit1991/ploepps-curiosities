namespace PloeppsApi.Dtos.Products;

// KAT: Product data returned by the API.
public record ProductResponseDto(
    Guid Id,
    string Name,
    string Description,
    string Category,
    decimal Price
);