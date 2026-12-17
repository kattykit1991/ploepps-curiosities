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

    // =========================
    // 1. REGAL DURCHSUCHEN
    // =========================
    // LINQ baut erst den Suchauftrag. In SQLite landet er unten bei ToListAsync.
    public async Task<List<ProductResponseDto>> GetAllAsync(
        string? q,
        string? category,
        decimal? minPrice,
        decimal? maxPrice)
    {
        var query = _context.Products.AsNoTracking(); // Nur lesen. EF braucht sich keine Objektänderungen zu merken.

        // Bei leerer Suche bleibt dieser Schritt weg. Trim räumt die Leerzeichen außen weg.
        if (!string.IsNullOrWhiteSpace(q))
        {
            var search = q.Trim().ToLowerInvariant(); // Gleiche Kleinschreibung wie lower() auf unserer SQLite-Verbindung.

            query = query.Where(p =>
                p.Name.ToLower().Contains(search));
        }

        // Kategorie ist ein exakter Treffer nach dem Aufräumen. Der Name oben darf ein Teiltreffer sein.
        if (!string.IsNullOrWhiteSpace(category))
        {
            var categoryFilter = category.Trim().ToLowerInvariant();

            query = query.Where(p =>
                p.Category.ToLower() == categoryFilter);
        }

        // Die Preisgrenzen zählen mit. Jeder weitere Where-Filter schränkt dieselbe Abfrage ein.
        if (minPrice.HasValue)
        {
            query = query.Where(p => p.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= maxPrice.Value);
        }

        // Sortieren und nur die Felder fürs Antwortformular auswählen. await wartet auf den DB-Auftrag.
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

    // =========================
    // 2. EIN PRODUKT HOLEN ODER ÄNDERN
    // =========================
    //
    // FindAsync sucht nach dem Primärschlüssel. EF schaut zuerst, ob es das Objekt schon verfolgt.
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

        // Add merkt die neue Entity im Context vor. Erst SaveChangesAsync schreibt sie ins Lager. 💾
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

        // FindAsync hat diese Entity geladen und EF verfolgt sie. Neue Werte setzen, dann speichert EF die Änderungen.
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

        // Remove merkt das Löschen vor. Das Lager prüft beim Schreiben, ob Bestellpositionen daran hängen.
        _context.Products.Remove(product);

        await _context.SaveChangesAsync();

        return true;
    }

    // Antwortformular aus dem Datensatz bauen. Die EF-Navigationen brauchen wir im Browser nicht.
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
