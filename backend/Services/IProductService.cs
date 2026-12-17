using PloeppsApi.Dtos.Products;

namespace PloeppsApi.Services;

// KAT: Defines which product operations our API can request.
public interface IProductService
{
    Task<List<ProductResponseDto>> GetAllAsync(
        string? q,
        string? category,
        decimal? minPrice,
        decimal? maxPrice
    );

    Task<ProductResponseDto?> GetByIdAsync(Guid id);

    Task<ProductResponseDto> CreateAsync(CreateProductDto dto);

    Task<ProductResponseDto?> UpdateAsync(Guid id, UpdateProductDto dto);

    Task<bool> DeleteAsync(Guid id);
}