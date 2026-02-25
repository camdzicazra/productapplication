using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ProductApi.Tests;

public class ProductServiceTests
{
    private async Task<AppDbContext> GetDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();

        context.Products.Add(new Product 
        { 
            ProductId = 1, 
            ProductName = "Test Laptop", 
            Brand = "Dell", 
            Price = 999.99,
            Description = "A fast laptop",
            Stock = 10
        });
        await context.SaveChangesAsync();

        return context;
    }

    [Fact]
    public async Task Test1()
    {
        //returns all products when no search term is provided
        var context = await GetDbContext();
        var service = new ProductService(context);

        var result = await service.GetAllProductsAsync(null);

        Assert.NotNull(result);
        Assert.Single(result);
    }

    [Fact]
    public async Task Test2()
    {
        //returns products when search term is provided
        var context = await GetDbContext();
        
        context.Products.Add(new Product 
        { 
            ProductId = 2, 
            ProductName = "Monitor", 
            Brand = "LG", 
            Price = 200, 
            Description = "4K Display", 
            Stock = 5 
        });
        await context.SaveChangesAsync();
        
        var service = new ProductService(context);

        var result = await service.GetAllProductsAsync("LG");

        Assert.NotNull(result);
        Assert.Single(result); 
        Assert.Equal("LG", result.First().Brand);
    }

    [Fact]
    public async Task Test3()
    {
        //adds new product into database
        var context = await GetDbContext();
        var service = new ProductService(context);
        
        var newProduct = new Product 
        { 
            ProductName = "New Mouse", 
            Brand = "Logitech", 
            Price = 49.99,
            Description = "Wireless",
            Stock = 50
        };

        var result = await service.CreateProductAsync(newProduct);
        var totalProducts = await context.Products.CountAsync();

        Assert.NotNull(result);
        Assert.Equal("New Mouse", result.ProductName);
        Assert.Equal(2, totalProducts); 
    }

    [Fact]
    public async Task Test4()
    {
        //tries to update product with false ID, returns null
        var context = await GetDbContext();
        var service = new ProductService(context);
        
        var nonExistentId = 999;
        var updatedProduct = new Product 
        { 
            ProductName = "Ghost Product", 
            Brand = "Boo", 
            Price = 0, 
            Description = "None", 
            Stock = 0 
        };

        var result = await service.UpdateProductAsync(nonExistentId, updatedProduct);

        Assert.Null(result); 
    }

    [Fact]
    public async Task Test5()
    {
        //tries to delete product where ID doesn't exists
        var context = await GetDbContext();
        var service = new ProductService(context);
        var nonExistentId = 999;

        var exception = await Record.ExceptionAsync(() => service.DeleteProductAsync(nonExistentId));

        Assert.Null(exception);
    }
}
