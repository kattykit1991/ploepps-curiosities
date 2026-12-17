using Microsoft.EntityFrameworkCore;
using PloeppsApi.Data;
using PloeppsApi.Endpoints;
using PloeppsApi.Errors;
using PloeppsApi.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// KAT: Nibbs needs access to our SQLite warehouse.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// KAT: Register our backend services.
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IReportService, ReportService>();

// KAT: Validate requests and standardize error responses.
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// KAT: Allow our local React frontend to communicate with Floof.
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173",
                "http://127.0.0.1:5173"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// KAT: Generate API documentation for Scalar.
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors("Frontend");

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
app.MapOrderEndpoints();
app.MapReportEndpoints();

app.Run();
