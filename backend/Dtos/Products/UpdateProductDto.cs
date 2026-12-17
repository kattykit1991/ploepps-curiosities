using System.ComponentModel.DataAnnotations;

namespace PloeppsApi.Dtos.Products;

// PUT schickt das ganze Produktformular. Welche Kuriosität gemeint ist, steht als ID in der URL.
public record UpdateProductDto(
    [Required]
    [StringLength(100, MinimumLength = 1)]
    string Name,

    // Beschreibung darf fehlen. Wenn sie mitkommt, sind höchstens 500 Zeichen drin.
    [StringLength(500)]
    string Description,

    [Required]
    [StringLength(50, MinimumLength = 1)]
    string Category,

    // Die Attributgrenzen sind Strings. EF spielt hier noch gar nicht mit.
    // ASP.NET prüft den decimal-Bereich und liest die Grenzen unabhängig von der Systemsprache.
    [Range(typeof(decimal), "0.01", "1000000",
        ParseLimitsInInvariantCulture = true)]
    decimal Price
);