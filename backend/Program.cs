using Microsoft.EntityFrameworkCore;
using PloeppsApi.Data;
using PloeppsApi.Endpoints;
using PloeppsApi.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// KAT: Nibbs needs access to our SQLite warehouse.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// KAT: Register our backend services.
builder.Services.AddScoped<IProductService, ProductService>();

// KAT: Validate incoming requests and standardize error responses.
builder.Services.AddValidation();
builder.Services.AddProblemDetails();

// KAT: Generate API documentation for Scalar.
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    // KAT: Give Floof a test interface during development.
    app.MapOpenApi();
    app.MapScalarApiReference();

    // KAT: Prepare and fill the warehouse if necessary.
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await context.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(context);
}

app.MapGet("/", () => "Welcome to Ploepp's Curiosities!");

app.MapProductEndpoints();

app.Run();