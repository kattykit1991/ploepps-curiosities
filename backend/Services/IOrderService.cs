using PloeppsApi.Dtos.Orders;

namespace PloeppsApi.Services;

// Floof kennt diese Zusagen. Die Implementierung und den SQLite-Zugriff steckt DI dahinter.
public interface IOrderService
{
    // Listenansicht ohne vollständige Belegzeilen.
    Task<List<OrderSummaryDto>> GetAllAsync();

    // Kompletter Beleg oder null, wenn die ID fehlt.
    Task<OrderResponseDto?> GetByIdAsync(Guid id);

    // Nimmt das Bestellformular und liefert den gespeicherten Beleg mit Nibbs’ Preisen.
    Task<OrderResponseDto> CreateAsync(CreateOrderDto dto);
}
