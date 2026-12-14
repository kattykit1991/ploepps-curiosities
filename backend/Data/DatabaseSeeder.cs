using Microsoft.EntityFrameworkCore;
using PloeppsApi.Models;

namespace PloeppsApi.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // KAT: Only fill the shelves if the product table is empty.
        if (await context.Products.AnyAsync())
        {
            return;
        }

        // KAT: Ploepp's initial collection of questionable curiosities.
        var products = new List<Product>
        {
            new()
            {
                Name = "Lone Sock of Doom",
                Description = "Nobody knows what happened to the other sock.",
                Category = "Cursed Objects",
                Price = 666.00m
            },
            new()
            {
                Name = "Unknown Object #047",
                Description = "Its purpose remains unknown.",
                Category = "Mysteries",
                Price = 12.00m
            },
            new()
            {
                Name = "Mushroom with Questionable Intentions",
                Description = "Do not turn your back on it.",
                Category = "Ingredients",
                Price = 25.00m
            },
            new()
            {
                Name = "Slightly Offended Aether Crystal",
                Description = "Handle with care and occasional compliments.",
                Category = "Crystals",
                Price = 149.99m
            },
            new()
            {
                Name = "Key to Something",
                Description = "Something, somewhere, probably has a lock.",
                Category = "Mysteries",
                Price = 7.00m
            },
            new()
            {
                Name = "Sock of Levitation",
                Description = "Floats away when left unattended.",
                Category = "Enchanted Objects",
                Price = 34.00m
            },
            new()
            {
                Name = "Jar of Suspicious Fog",
                Description = "Opening the jar is strongly discouraged.",
                Category = "Mysteries",
                Price = 18.50m
            },
            new()
            {
                Name = "Spoon of Mild Inconvenience",
                Description = "Always slightly too small for your soup.",
                Category = "Cursed Objects",
                Price = 4.50m
            },
            new()
            {
                Name = "Pocket-Sized Thundercloud",
                Description = "Occasionally grumpy. Keep away from metal.",
                Category = "Enchanted Objects",
                Price = 89.00m
            },
            new()
            {
                Name = "Emotionally Unavailable Pebble",
                Description = "Will not respond to compliments.",
                Category = "Crystals",
                Price = 2.00m
            }
        };

        // KAT: Add the products and save them to the database.
        context.Products.AddRange(products);
        await context.SaveChangesAsync();
    }
}