using PloeppsApi.Dtos.Products;
using PloeppsApi.Services;

namespace PloeppsApi.Endpoints;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpoints(
        this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/products")
            .WithTags("Products");

        // GET: Retrieve products with optional filters.
        group.MapGet("/", async (
            IProductService service,
            string? q,
            string? category,
            decimal? minPrice,
            decimal? maxPrice) =>
        {
            if (minPrice < 0 ||
                maxPrice < 0 ||
                minPrice > maxPrice)
            {
                return Results.Problem(
                    title: "Invalid price range",
                    detail: "Please provide a valid price range.",
                    statusCode: 400
                );
            }

            var products = await service.GetAllAsync(
                q,
                category,
                minPrice,
                maxPrice
            );

            return Results.Ok(products);
        })
        .WithName("GetProducts")
        .WithSummary("Retrieve and filter products")
        .Produces<List<ProductResponseDto>>(200)
        .ProducesProblem(400);

        // GET: Retrieve one product.
        group.MapGet("/{id:guid}", async (
            Guid id,
            IProductService service) =>
        {
            var product = await service.GetByIdAsync(id);

            if (product is null)
            {
                return Results.Problem(
                    title: "Product not found",
                    statusCode: 404
                );
            }

            return Results.Ok(product);
        })
        .WithName("GetProductById")
        .WithSummary("Retrieve a product by ID")
        .Produces<ProductResponseDto>(200)
        .ProducesProblem(404);

        // POST: Create a product.
        group.MapPost("/", async (
            CreateProductDto dto,
            IProductService service) =>
        {
            var product = await service.CreateAsync(dto);

            return Results.Created(
                $"/products/{product.Id}",
                product
            );
        })
        .WithName("CreateProduct")
        .WithSummary("Create a new product")
        .Produces<ProductResponseDto>(201)
        .ProducesValidationProblem();

        // PUT: Update a product.
        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateProductDto dto,
            IProductService service) =>
        {
            var product = await service.UpdateAsync(id, dto);

            if (product is null)
            {
                return Results.Problem(
                    title: "Product not found",
                    statusCode: 404
                );
            }

            return Results.Ok(product);
        })
        .WithName("UpdateProduct")
        .WithSummary("Update an existing product")
        .Produces<ProductResponseDto>(200)
        .ProducesValidationProblem()
        .ProducesProblem(404);

        // DELETE: Remove a product.
        group.MapDelete("/{id:guid}", async (
            Guid id,
            IProductService service) =>
        {
            var deleted = await service.DeleteAsync(id);

            if (!deleted)
            {
                return Results.Problem(
                    title: "Product not found",
                    statusCode: 404
                );
            }

            return Results.NoContent();
        })
        .WithName("DeleteProduct")
        .WithSummary("Delete a product")
        .Produces(204)
        .ProducesProblem(404)
        .ProducesProblem(409);

        return group;
    }
}