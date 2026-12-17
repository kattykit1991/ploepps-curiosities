using System.ComponentModel.DataAnnotations;

namespace PloeppsApi.Dtos.Orders;

// Bestellformular für Floof. Required prüft, ob Items da ist, MinLength zählt die Positionen.
public record CreateOrderDto(
    [Required]
    [MinLength(1)]
    List<CreateOrderItemDto> Items
);
