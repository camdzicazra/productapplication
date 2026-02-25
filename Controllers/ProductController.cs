using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")] 
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Finds all products in the database
    /// </summary>
    /// <returns>A list of products</returns>
    /// <response code="200">Returns the list of products</response>
    /// <response code="400">Returns information about empty database</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Product>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll([FromQuery] string? search) 
    {
        var products = await _productService.GetAllProductsAsync(search);
        
        if (products == null)
        {
            var error = new ErrorResponse 
            { 
                ErrorCode = 404, 
                Description = "No products found" 
            };
            return NotFound(error); 
        }
        
        return Ok(products); 
    }



    /// <summary>
    /// Finds a specific product from the database by ID
    /// </summary>
    /// <param name="id">ID of the product we want to find</param>
    /// <returns>A single product object</returns>
    /// <response code="200">Returns the requested product</response>
    /// <response code="400">If the provided ID is 0 or a negative number</response>
    /// <response code="404">If no product matches the provided ID</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Product),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
        {
            var error = new ErrorResponse 
            { 
                ErrorCode = 400, 
                Description = "Product ID must be greater than zero." 
            };
            return BadRequest(error);
        }

        var product = await _productService.GetProductByIdAsync(id);

        if (product == null)
        {
            var error = new ErrorResponse 
            { 
                ErrorCode = 404, 
                Description = $"Product with ID {id} was not found." 
            };
            return NotFound(error);
        }

        return Ok(product); 
    }



    /// <summary>
    /// Adds a new product in the database
    /// </summary>
    /// <param name="productDto">The product details without the ID</param>
    /// <returns>New product</returns>
    /// <response code="201">Successfully added new product</response>
    /// <response code="400">If the provided data is invalid</response>
    [HttpPost]
    [ProducesResponseType(typeof(Product), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] ProductDto productDto)
    {
        // Mapping ProductDTO to the real database model
        var productToCreate = new Product
        {
            ProductName = productDto.ProductName,
            Brand = productDto.Brand,
            Price = productDto.Price,
            Description = productDto.Description,
            Stock = productDto.Stock
        };

        var createdProduct = await _productService.CreateProductAsync(productToCreate);

        return CreatedAtAction(nameof(GetById), new { id = createdProduct.ProductId }, createdProduct);
    }



    /// <summary>
    /// Updates existing product
    /// </summary>
    /// <param name="id">The ID of the product to update</param>
    /// <param name="productDto">The updated product details</param>
    /// <response code="200">Successfully updated the product</response>
    /// <response code="404">If the product ID was not found</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] ProductDto productDto)
    {
        var productToUpdate = new Product
        {
            ProductName = productDto.ProductName,
            Brand = productDto.Brand,
            Price = productDto.Price,
            Description = productDto.Description,
            Stock = productDto.Stock
        };

        var updatedProduct = await _productService.UpdateProductAsync(id, productToUpdate);

        if (updatedProduct == null)
        {
            var error = new ErrorResponse { ErrorCode = 404, Description = $"Product with ID {id} not found." };
            return NotFound(error);
        }

        return Ok(updatedProduct);
    }



    /// <summary>
    /// Deletes a product from the database.
    /// </summary>
    /// <param name="id">The ID of the product to delete</param>
    /// <response code="200">Successfully deleted the product</response>
    /// <response code="404">If the product ID was not found</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _productService.DeleteProductAsync(id);

        if (!deleted)
        {
            var error = new ErrorResponse { ErrorCode = 404, Description = $"Product with ID {id} not found." };
            return NotFound(error);
        }

        return Ok("Successfully deleted the product"); 
    }
}