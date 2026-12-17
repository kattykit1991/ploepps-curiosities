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

    // =========================
    // 1. BESTELLARCHIV LESEN
    // =========================
    // Select baut direkt kurze Antwortformulare. Neueste Bestellungen stehen oben.
    public async Task<List<OrderSummaryDto>> GetAllAsync()
    {
        // AsNoTracking spart Änderungsverfolgung beim Lesen. ToListAsync bzw. FirstOrDefaultAsync schickt die Abfrage los.
        return await _context.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderSummaryDto(
                o.Id,
                o.CreatedAt,
                o.Items.Sum(i => i.Quantity), // Stückzahl aufsummieren. Drei gleiche Socken zählen als drei Stück.
                o.TotalAmount
            ))
            .ToListAsync();
    }

    // Die Rechnung lädt zusätzlich die Zeilen. Stückpreis und Positionssumme kommen aus OrderItem.
    public async Task<OrderResponseDto?> GetByIdAsync(Guid id)
    {
        // AsNoTracking spart Änderungsverfolgung beim Lesen. ToListAsync bzw. FirstOrDefaultAsync schickt die Abfrage los.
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

    // =========================
    // 2. BESTELLUNG ZUSAMMENPACKEN
    // =========================
    // Das Formular nennt Produkte und Mengen. Nibbs holt alle verbindlichen Preise aus dem Lager.
    public async Task<OrderResponseDto> CreateAsync(
        CreateOrderDto dto)
    {
        // Erst das Formular komplett prüfen. Bis hier wurde noch nichts ans Lager geschickt.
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

        // Distinct sammelt jede Produkt-ID einmal. Das reduziert die Datenbankabfrage auch bei doppelten Positionen.
        var productIds = dto.Items
            .Select(i => i.ProductId)
            .Distinct()
            .ToList();

        // Einmal alle benötigten Produkte holen. Das Dictionary findet später zu jeder ID das passende Objekt.
        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        // Wenn eine ID fehlt, bricht die ganze Bestellung hier ab. Keine halben Belege.
        if (products.Count != productIds.Count)
        {
            throw new ArgumentException(
                "One or more requested products do not exist.");
        }

        var order = new Order();

        // Für jede Formularzeile eine Belegzeile bauen. Der Dictionary-Zugriff ist nach der Existenzprüfung sicher.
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
                UnitPrice = product.Price, // Kopie fürs Archiv. Spätere Änderungen am Regalpreis landen nicht hier.
                LineTotal = product.Price * requestedItem.Quantity // Stückpreis × Menge auf dieser Zeile.
            };

            order.Items.Add(orderItem);
        }

        order.TotalAmount = order.Items.Sum(i => i.LineTotal); // Alle Positionssummen zum Rechnungsbetrag addieren.

        // EF verfolgt den Beleg samt Items als Ganzes. SaveChangesAsync schreibt den Graph in einer Transaktion. 💾
        _context.Orders.Add(order);

        await _context.SaveChangesAsync();

        // Nach dem Speichern bekommt Plöpp die neue ID, Datum, Betrag und Positionen fürs Ergebnis.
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
