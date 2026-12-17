using PloeppsApi.Dtos.Products;

namespace PloeppsApi.Services;

// Das Interface ist Floofs Bestellzettel für den Produktservice. Wie Nibbs arbeitet, steht in ProductService.
public interface IProductService
{
    // Task liefert die Liste nach dem Laden. ? bei den Parametern heißt, der Filter darf fehlen.
    Task<List<ProductResponseDto>> GetAllAsync(
        string? q,
        string? category,
        decimal? minPrice,
        decimal? maxPrice
    );

    // Ein nullable Antwortformular: null heißt, die ID wurde nicht gefunden.
    Task<ProductResponseDto?> GetByIdAsync(Guid id);

    Task<ProductResponseDto> CreateAsync(CreateProductDto dto);

    Task<ProductResponseDto?> UpdateAsync(Guid id, UpdateProductDto dto);

    // true: gelöscht. false: ID gab’s nicht. DB-Fehler dürfen als Exception nach oben.
    Task<bool> DeleteAsync(Guid id);
}