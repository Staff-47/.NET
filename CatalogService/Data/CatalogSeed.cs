using CatalogService.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Data;

public static class CatalogSeed
{
    public static async Task SeedAsync(CatalogDbContext db)
    {
        // Ensure database exists. For LocalDB, create it via migrations.
        // Here we only insert data if tables exist.
        if (!await db.Database.CanConnectAsync())
        {
            return;
        }

        if (await db.Categories.AnyAsync() || await db.Products.AnyAsync())
        {
            return;
        }

        var catFood = new Category { Name = "Food" };
        var catElectronics = new Category { Name = "Electronics" };
        var catAccessories = new Category { Name = "Accessories" };

        db.Categories.AddRange(catFood, catElectronics, catAccessories);
        await db.SaveChangesAsync();

        var p1 = new Product
        {
            Sku = "SKU-CHICKEN-001",
            Name = "Corn-fed Roasted Chicken",
            ShortDescription = "Classic Sunday roast main",
            Price = 14.99m,
            Currency = "GBP",
            Detail = new ProductDetail
            {
                FullDescription = "Half chicken, roasted and served hot",
                Material = null,
                WeightKg = 0.7
            },
            Images =
            {
                new ProductImage { Url = "https://example.com/img/chicken-1.jpg", SortOrder = 1 },
                new ProductImage { Url = "https://example.com/img/chicken-2.jpg", SortOrder = 2 }
            }
        };

        var p2 = new Product
        {
            Sku = "SKU-YORKSHIRE-001",
            Name = "Yorkshire Pudding",
            ShortDescription = "Traditional side",
            Price = 3.50m,
            Currency = "GBP",
            Detail = new ProductDetail
            {
                FullDescription = "Freshly baked Yorkshire pudding",
                WeightKg = 0.15
            }
        };

        db.Products.AddRange(p1, p2);
        await db.SaveChangesAsync();

        db.ProductCategories.AddRange(
            new ProductCategory { ProductId = p1.Id, CategoryId = catFood.Id },
            new ProductCategory { ProductId = p2.Id, CategoryId = catFood.Id },
            new ProductCategory { ProductId = p2.Id, CategoryId = catAccessories.Id } // just to show M:N
        );

        await db.SaveChangesAsync();
    }
}
