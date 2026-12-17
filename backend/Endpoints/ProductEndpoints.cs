using PloeppsApi.Dtos.Products;
using PloeppsApi.Services;

namespace PloeppsApi.Endpoints;

public static class ProductEndpoints
{
    // this am ersten Parameter macht das zur Erweiterungsmethode. In Program steht dann app.MapProductEndpoints().
    public static RouteGroupBuilder MapProductEndpoints(
        this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/products")
            .WithTags("Products"); // Scalar fasst die Routen unter Products zusammen.

        // =========================
        // 1. REGAL LESEN (GET)
        // =========================
        // ASP.NET holt q, category und Preise aus der Query. Der Service kommt aus DI.
        group.MapGet("/", async (
            IProductService service,
            string? q,
            string? category,
            decimal? minPrice,
            decimal? maxPrice) =>
        {
            // Fehlende Grenzen sind okay. Negative Werte oder ein Minimum über dem Maximum ergeben 400.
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
        // Name, Kurztext und erwartete Antwort landen als Metadaten in OpenAPI.
        .WithName("GetProducts")
        .WithSummary("Retrieve and filter products")
        .Produces<List<ProductResponseDto>>(200)
        .ProducesProblem(400);

        // :guid prüft das URL-Muster. Eine gültige, aber unbekannte GUID landet unten im 404.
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

        // =========================
        // 2. REGAL ÄNDERN (POST / PUT / DELETE)
        // =========================
        // JSON aus dem Body kommt als validiertes Formular beim Handler an.
        group.MapPost("/", async (
            CreateProductDto dto,
            IProductService service) =>
        {
            var product = await service.CreateAsync(dto);

            // 201 + Location. Die URL führt zur neuen Kuriosität und im Body steht das Antwortformular.
            return Results.Created(
                $"/products/{product.Id}",
                product
            );
        })
        .WithName("CreateProduct")
        .WithSummary("Create a new product")
        .Produces<ProductResponseDto>(201)
        .ProducesValidationProblem();

        // PUT mit Produkt-ID nimmt die neuen Werte für das ganze Formular entgegen.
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

        // DELETE liefert bei Erfolg 204 ganz ohne Body. Ein FK-Konflikt läuft über den globalen Handler.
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