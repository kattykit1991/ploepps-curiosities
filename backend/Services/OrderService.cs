using Microsoft.EntityFrameworkCore;
using PloeppsApi.Data;
using PloeppsApi.Dtos.Orders;
using PloeppsApi.Models;

namespace PloeppsApi.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    // KAT: Retrieve a compact overview of all previous orders.
    public async Task<List<OrderSummaryDto>> GetAllAsync()
    {
        return await _context.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderSummaryDto(
                o.Id,
                o.CreatedAt,
                o.Items.Sum(i => i.Quantity),
                o.TotalAmount
            ))
            .ToListAsync();
    }

    // KAT: Retrieve a complete receipt for one order.
    public async Task<OrderResponseDto?> GetByIdAsync(Guid id)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Select(o => new OrderResponseDto(
                o.Id,
                o.CreatedAt,
                o.TotalAmount,
                o.Items.Select(i => new OrderItemResponseDto(
                    i.ProductId,
                    i.Product.Name,
                    i.Quantity,
                    i.UnitPrice,
                    i.LineTotal
                )).ToList()
            ))
            .FirstOrDefaultAsync();
    }

    // KAT: Nibbs calculates prices using the database,
    // not prices supplied by the customer.
    public async Task<OrderResponseDto> CreateAsync(
        CreateOrderDto dto)
    {
        if (dto.Items is null || dto.Items.Count == 0)
        {
            throw new ArgumentException(
                "An order must contain at least one product.");
        }

        if (dto.Items.Any(i =>
            i is null ||
            i.ProductId == Guid.Empty ||
            i.Quantity < 1 ||
            i.Quantity > 1000))
        {
            throw new ArgumentException(
                "Every order item requires a valid product and quantity.");
        }

        var productIds = dto.Items
            .Select(i => i.ProductId)
            .Distinct()
            .ToList();

        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        if (products.Count != productIds.Count)
        {
            throw new ArgumentException(
                "One or more requested products do not exist.");
        }

        var order = new Order();

        foreach (var requestedItem in dto.Items)
        {
            var product = products[requestedItem.ProductId];

            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                Order = order,
                ProductId = product.Id,
                Product = product,
                Quantity = requestedItem.Quantity,
                UnitPrice = product.Price,
                LineTotal = product.Price * requestedItem.Quantity
            };

            order.Items.Add(orderItem);
        }

        order.TotalAmount = order.Items.Sum(i => i.LineTotal);

        // KAT: Save the complete order and its items together.
        _context.Orders.Add(order);

        await _context.SaveChangesAsync();

        return new OrderResponseDto(
            order.Id,
            order.CreatedAt,
            order.TotalAmount,
            order.Items.Select(i => new OrderItemResponseDto(
                i.ProductId,
                i.Product.Name,
                i.Quantity,
                i.UnitPrice,
                i.LineTotal
            )).ToList()
        );
    }
}
