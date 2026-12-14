using Microsoft.EntityFrameworkCore;
using PloeppsApi.Data;

var builder = WebApplication.CreateBuilder(args);

// KAT: Register our database context and configure SQLite.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// KAT: Apply migrations and seed the database during development.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await context.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(context);
}

// KAT: Temporary endpoint to verify that the API is running.
app.MapGet("/", () => "Welcome to Ploepp's Curiosities!");

app.Run();