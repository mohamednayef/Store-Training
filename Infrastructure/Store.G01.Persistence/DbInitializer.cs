using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Store.G01.Domain.Contracts;
using Store.G01.Domain.Entities.Products;
using Store.G01.Persistence.Data.Contexts;

namespace Store.G01.Persistence;

public class DbInitializer(StoreDbContext _context) : IDbInitializer
{
    // private readonly StoreDbContext _context;
    //
    // public DbInitializer(StoreDbContext context)
    // {
    //     _context = context;
    // }

    public async Task InitializeAsync()
    {
        // create db
        // update db
        
        if (_context.Database.GetPendingMigrationsAsync().GetAwaiter().GetResult().Any())
        {
            await _context.Database.MigrateAsync();
        }

        
        // seed data
        // product types

        if (!_context.ProductBrands.Any())
        {
            // 1. read data from json
            var typesData = await File.ReadAllTextAsync(@"../Infrastructure/Store.G01.Persistence/Data/DataSeeding/types.json");
            //'/Users/mohamednayef/Documents/routeASPDotNet/EngAhmedAmin/08 Asp.Net Core Web Apis/Store.G01.Solution/Infrastructure/Store.G01.Persistence/Data/DataSeeding/brands.json'
        
            // 2. convert json string to list<Type>
            var types = JsonSerializer.Deserialize<List<ProductType>>(typesData);

            // 3. add the list to the DB
            if (types is not null && types.Count > 0) 
            {
                await _context.ProductTypes.AddRangeAsync(types);
            }
        
        }
        
        // product brand
        if (!_context.ProductBrands.Any())
        {
            var brandsData = await File.ReadAllTextAsync(@"../Infrastructure/Store.G01.Persistence/Data/DataSeeding/brands.json");
            var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);
            if (brands is not null && brands.Count > 0)
            {
                await _context.ProductBrands.AddRangeAsync(brands);
            }
        }
        
        // product 
        if (!_context.Products.Any())
        {
            var productsData = await File.ReadAllTextAsync(@"../Infrastructure/Store.G01.Persistence/Data/DataSeeding/products.json");
            var products = JsonSerializer.Deserialize<List<Product>>(productsData);
            if (products is not null && products.Count > 0)
            {
                await _context.Products.AddRangeAsync(products);
            }
        }
        
        await _context.SaveChangesAsync();
        

    }
}