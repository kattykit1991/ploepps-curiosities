using PloeppsApi.Dtos.Orders;
using PloeppsApi.Services;

namespace PloeppsApi.Endpoints;

public static class OrderEndpoints
{
    public static RouteGroupBuilder MapOrderEndpoints(
        this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/orders")
            .WithTags("Orders");

        // KAT: Display the order history.
        group.MapGet("/", async (IOrderService service) =>
        {
            var orders = await service.GetAllAsync();

            return Results.Ok(orders);
        })
        .WithName("GetOrders")
        .WithSummary("Retrieve all orders")
        .Produces<List<OrderSummaryDto>>(200);

        // KAT: Display a single receipt.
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

        // KAT: Place a new order.
        group.MapPost("/", async (
            CreateOrderDto dto,
            IOrderService service) =>
        {
            try
            {
                var order = await service.CreateAsync(dto);

                return Results.Created(
                    $"/orders/{order.Id}",
                    order
                );
            }
            catch (ArgumentException exception)
            {
                return Results.Problem(
                    title: "Invalid order",
                    detail: exception.Message,
                    statusCode: 400
                );
            }
        })
        .WithName("CreateOrder")
        .WithSummary("Place a new order")
        .Produces<OrderResponseDto>(201)
        .ProducesValidationProblem()
        .ProducesProblem(400);

        return group;
    }
}
