using Microsoft.EntityFrameworkCore;
using PloeppsApi.Data;
using PloeppsApi.Endpoints;
using PloeppsApi.Errors;
using PloeppsApi.Services;
using Scalar.AspNetCore;

// Der Builder sammelt Konfiguration und Services. Nach Build steht die Web-App.
var builder = WebApplication.CreateBuilder(args);

// =========================
// 1. WAS BRAUCHT FLOOF?
// =========================

// Das Lager ist eine SQLite-Datei. Der Connection String sagt EF Core, wo sie liegt.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// DI-Spickzettel 👻 Floof fragt nach einem Interface, ASP.NET baut die passende Klasse.
// Scoped = eine Instanz pro Request. Nibbs und sein DbContext teilen sich diesen Scope.
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IReportService, ReportService>();

// Beim Lesen der Bestellformulare prüft ASP.NET die DataAnnotations.
// ProblemDetails gibt Fehlern eine gemeinsame JSON-Form. Der Handler fängt Exceptions ab.
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Plöpp und Floof laufen auf verschiedenen Ports. Für den Browser sind das zwei Origins.
// Auch localhost und 127.0.0.1 sind verschiedene Origins, deshalb stehen beide hier.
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

// OpenAPI beschreibt die API als JSON. Scalar macht daraus eine Oberfläche zum Ausprobieren.
builder.Services.AddOpenApi();

var app = builder.Build();

// =========================
// 2. REQUESTS DURCHLASSEN
// =========================
//
// Die Reihenfolge zählt. Der Exception Handler kann Fehler aus späteren Schritten auffangen.
app.UseExceptionHandler();
app.UseStatusCodePages(); // Leere Fehlerantworten (z. B. Route fehlt) bekommen mit AddProblemDetails einen Body.
app.UseCors("Frontend"); // Erlaubte Browser-Requests bekommen die passenden CORS-Header.

if (app.Environment.IsDevelopment())
{
    // Floofs Spielwiese im Development öffnen.
    app.MapOpenApi();
    app.MapScalarApiReference();

    // Beim Start gibt es noch keinen Request-Scope. Für den DbContext machen wir kurz einen eigenen auf.
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    // Erst die Tabellen auf den Stand der Migrationen bringen. Dann Erstbefüllung versuchen.
    await context.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(context);
}

app.MapGet("/", () => "Welcome to Ploepp's Curiosities!")
    .WithName("GetWelcome")
    .WithSummary("Check that the API is running")
    .Produces<string>(200, "text/plain");

// Die Gruppen hängen ihre Minimal-API-Handler an die App. Kein Controller dazwischen.
app.MapProductEndpoints();
app.MapOrderEndpoints();
app.MapReportEndpoints();

app.Run(); // Ab hier lauscht Floof auf HTTP-Anfragen.
