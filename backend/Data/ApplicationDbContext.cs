using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PloeppsApi.Models;

namespace PloeppsApi.Data;

public class ApplicationDbContext : DbContext
{
    // DI reicht Optionen wie SQLite-Provider und Dateipfad an den DbContext weiter.
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
        // SQLite kennt bei lower() standardmäßig nur ASCII. Auf dieser Verbindung bekommt SQL
        // dieselbe kulturunabhängige Kleinschreibung wie der Suchtext in C#. ÄTHER findet äther. 👻
        var connection = (SqliteConnection)Database.GetDbConnection();
        connection.CreateFunction<string?, string?>(
            "lower", value => value?.ToLowerInvariant(), isDeterministic: true);
    }

    // DbSet = Einstieg in die jeweilige Tabelle. Hier hängen LINQ-Abfragen und Änderungen dran.
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    // Fluent API = EF-Regeln als Kette von Methodenaufrufen. Daraus entsteht das Modell für die Migrationen.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. PRODUKTE · Welche Spalten sind Pflicht und wie lang darf Text sein?
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.Description)
                .HasMaxLength(500);

            entity.Property(p => p.Category)
                .IsRequired()
                .HasMaxLength(50);

            // Im EF-Modell sind 18 Stellen vorgesehen, davon 2 nach dem Komma. SQLite erzwingt das hier nicht.
            entity.Property(p => p.Price)
                .HasPrecision(18, 2);
        });

        // 2. BESTELLUNGEN · Geldbeträge, UTC-Zeit und die Verbindung zu den Positionen.
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            // Hin: in UTC umrechnen und als DateTime ablegen. Zurück: UTC markieren und den Offset ergänzen.
            // So kann SQLite die Zeitwerte für den Tagesbericht direkt vergleichen.
            entity.Property(o => o.CreatedAt)
                .HasConversion(
                    value => value.UtcDateTime,
                    value => new DateTimeOffset(
                        DateTime.SpecifyKind(value, DateTimeKind.Utc)));

            // Eine Bestellung hat viele Positionen. OrderId hält alle am selben Beleg.
            // Wenn die Bestellung gelöscht wird, hängen ihre Positionen mit dran (Cascade).
            entity.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 3. POSITIONEN · Eigene ID, zwei Geldwerte und ein Verweis aufs Produkt.
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.Property(i => i.UnitPrice)
                .HasPrecision(18, 2);

            entity.Property(i => i.LineTotal)
                .HasPrecision(18, 2);

            // ProductId zeigt zurück aufs Produkt. Restrict schützt Produkte mit bestehenden Belegen vor dem Löschen.
            entity.HasOne(i => i.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
