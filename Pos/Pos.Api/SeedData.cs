using Microsoft.EntityFrameworkCore;
using Pos.Data;
using Pos.Domain.Entities;

namespace Pos.Api;

public static class SeedData
{
    public static async Task EnsureSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PosDbContext>();

        await db.Database.MigrateAsync();

        if (!await db.Categories.AnyAsync())
        {
            var cat1 = new Category { Name = "Ana Yemekler", SortOrder = 1 };
            var cat2 = new Category { Name = "İçecekler", SortOrder = 2 };

            db.Categories.AddRange(cat1, cat2);

            db.Products.AddRange(
 
    new Product
    {
        Name = "Köfte",
        Category = cat1,
        Price = 250,
        VatRate = 10,
        Barcode = "869000000001",
        ImageUrl = "https://picsum.photos/seed/kofte/300/200"
    },

    new Product
    {
        Name = "Döner",
        Category = cat1,
        Price = 220,
        VatRate = 10,
        Barcode = "869000000002",
        ImageUrl = "https://picsum.photos/seed/doner/300/200"
    }


    );


            await db.SaveChangesAsync();
        }
    }
}
