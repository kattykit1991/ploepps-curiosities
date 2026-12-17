using PloeppsApi.Dtos.Orders;
using PloeppsApi.Services;

namespace PloeppsApi.Endpoints;

public static class OrderEndpoints
{
    public static RouteGroupBuilder MapOrderEndpoints(
        this IEndpointRouteBuilder routes)
    {
        // Gemeinsamer URL-Anfang und Scalar-Tag für alle Bestellrouten.
        var group = routes.MapGroup("/orders")
            .WithTags("Orders");

        // GET /orders liefert die kompakten Einträge fürs Archiv. Auch eine leere Liste ist 200.
        group.MapGet("/", async (IOrderService service) =>
        {
            var orders = await service.GetAllAsync();

            return Results.Ok(orders);
        })
        .WithName("GetOrders")
        .WithSummary("Retrieve all orders")
        .Produces<List<OrderSummaryDto>>(200);

        // GET mit GUID liefert den Beleg. Bei gültiger, unbekannter ID gibt Floof 404 zurück.
        group.MapGet("/{id:guid}", async (
            Guid id,
            IOrderService service) =>
        {
            var order = await service.GetByIdAsync(id);

            if (order is null)
            {
                return Results.Problem(
                    title: "Order not found",
                    statusCode: 404
                );
            }

            return Results.Ok(order);
        })
        .WithName("GetOrderById")
        .WithSummary("Retrieve a complete order")
        .Produces<OrderResponseDto>(200)
        .ProducesProblem(404);

        // POST liest das Bestellformular aus dem JSON-Body. Die automatische DTO-Validierung läuft vor dem Handler.
        group.MapPost("/", async (
            CreateOrderDto dto,
            IOrderService service) =>
        {
            try
            {
                var order = await service.CreateAsync(dto);

                // 201 mit Location zum Beleg. Im Body stehen Nibbs’ echte Beträge.
                return Results.Created(
                    $"/orders/{order.Id}",
                    order
                );
            }
            // Fachlich ungültige Positionen fallen erst beim Prüfen im Service auf.
            // Floof packt die Meldung ins Fehlerfeld Items, damit Plöpp sie wie andere Formularfehler lesen kann.
            catch (ArgumentException exception)
            {
                return Results.ValidationProblem(
                    new Dictionary<string, string[]>
                    {
                        [nameof(dto.Items)] = [exception.Message]
                    },
                    title: "Invalid order",
                    detail: exception.Message
                );
            }
        })
        .WithName("CreateOrder")
        .WithSummary("Place a new order")
        .Produces<OrderResponseDto>(201)
        .ProducesValidationProblem();

        return group;
    }
}
