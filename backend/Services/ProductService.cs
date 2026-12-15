using Microsoft.EntityFrameworkCore;
using PloeppsApi.Data;
using PloeppsApi.Dtos.Products;
using PloeppsApi.Models;

namespace PloeppsApi.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    // KAT: Build the database query depending on the requested filters.
    public async Task<List<ProductResponseDto>> GetAllAsync(
        string? q,
        string? category,
        decimal? minPrice,
        decimal? maxPrice)
    {
        var query = _context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var search = q.Trim().ToLower();

            query = query.Where(p =>
                p.Name.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var categoryFilter = category.Trim().ToLower();

            query = query.Where(p =>
                p.Category.ToLower() == categoryFilter);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= maxPrice.Value);
        }

        return await query
            .OrderBy(p => p.Name)
            .Select(p => new ProductResponseDto(
                p.Id,
                p.Name,
                p.Description,
                p.Category,
                p.Price
            ))
            .ToListAsync();
    }

    public async Task<ProductResponseDto?> GetByIdAsync(Guid id)
    {
        var product = await _context.Products.FindAsync(id);

        return product is null ? null : ToDto(product);
    }

    public async Task<ProductResponseDto> CreateAsync(
        CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim() ?? string.Empty,
            Category = dto.Category.Trim(),
            Price = dto.Price
        };

        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        return ToDto(product);
    }

    public async Task<ProductResponseDto?> UpdateAsync(
        Guid id,
        UpdateProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null)
        {
            return null;
        }

        product.Name = dto.Name.Trim();
        product.Description = dto.Description?.Trim() ?? string.Empty;
        product.Category = dto.Category.Trim();
        product.Price = dto.Price;

        await _context.SaveChangesAsync();

        return ToDto(product);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null)
        {
            return false;
        }

        _context.Products.Remove(product);

        await _context.SaveChangesAsync();

        return true;
    }

    // KAT: Convert a database entity into a public API response.
    private static ProductResponseDto ToDto(Product product)
    {
        return new ProductResponseDto(
            product.Id,
            product.Name,
            product.Description,
            product.Category,
            product.Price
        );
    }
}