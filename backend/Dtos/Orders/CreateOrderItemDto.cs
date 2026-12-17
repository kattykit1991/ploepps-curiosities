using System.ComponentModel.DataAnnotations;

namespace PloeppsApi.Dtos.Orders;

// KAT: The customer selects a product and the desired quantity.
public record CreateOrderItemDto(
    Guid ProductId,

    [Range(1, 1000)]
    int Quantity
);
