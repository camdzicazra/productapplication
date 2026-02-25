using Microsoft.EntityFrameworkCore;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;
    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync(string? search = null)
{
    var query = _context.Products.AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(p => 
            p.ProductName.ToLower().Contains(search.ToLower()) || 
            p.Brand.ToLower().Contains(search.ToLower()));
    }

    return await query.ToListAsync();
}

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }
    public async Task<Product> CreateProductAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product?> UpdateProductAsync(int id, Product updatedProduct)
    {
        var existingProduct = await _context.Products.FindAsync(id);
        
        if (existingProduct == null) 
        {
            return null;
        }

        existingProduct.ProductName = updatedProduct.ProductName;
        existingProduct.Brand = updatedProduct.Brand;
        existingProduct.Price = updatedProduct.Price;
        existingProduct.Description = updatedProduct.Description;
        existingProduct.Stock = updatedProduct.Stock;

        await _context.SaveChangesAsync();
        return existingProduct;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var existingProduct = await _context.Products.FindAsync(id);
        
        if (existingProduct == null) 
        {
            return false;
        }

        _context.Products.Remove(existingProduct);
        await _context.SaveChangesAsync();
        return true;
    }
}