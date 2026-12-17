using System.ComponentModel.DataAnnotations;

namespace PloeppsApi.Dtos.Orders;

// KAT: A new order contains at least one product.
public record CreateOrderDto(
    [Required]
    [MinLength(1)]
    List<CreateOrderItemDto> Items
);
