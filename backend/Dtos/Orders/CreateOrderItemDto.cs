using System.ComponentModel.DataAnnotations;

namespace PloeppsApi.Dtos.Orders;

// Pro Zeile kommen Produkt-ID und Stückzahl rein. Den Preis holt Nibbs selbst aus dem Lager.
public record CreateOrderItemDto(
    Guid ProductId,

    [Range(1, 1000)] // Pro Position mindestens 1 und höchstens 1000 Stück.
    int Quantity
);
