using PloeppsApi.Dtos.Orders;

namespace PloeppsApi.Services;

public interface IOrderService
{
    Task<List<OrderSummaryDto>> GetAllAsync();

    Task<OrderResponseDto?> GetByIdAsync(Guid id);

    Task<OrderResponseDto> CreateAsync(CreateOrderDto dto);
}
