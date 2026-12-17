using System.ComponentModel.DataAnnotations;

namespace PloeppsApi.Dtos.Products;

// KAT: Data required to update an existing product.
public record UpdateProductDto(
    [Required]
    [StringLength(100, MinimumLength = 1)]
    string Name,

    [StringLength(500)]
    string Description,

    [Required]
    [StringLength(50, MinimumLength = 1)]
    string Category,

    [Range(typeof(decimal), "0.01", "1000000",
        ParseLimitsInInvariantCulture = true)]
    decimal Price
);