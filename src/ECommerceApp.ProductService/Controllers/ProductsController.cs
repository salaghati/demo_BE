using ECommerceApp.Core.DTOs;
using ECommerceApp.Core.Interfaces;
using ECommerceApp.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.ProductService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly ISearchService _searchService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductRepository productRepository,
        ISearchService searchService,
        INotificationService notificationService,
        ILogger<ProductsController> logger)
    {
        _productRepository = productRepository;
        _searchService = searchService;
        _notificationService = notificationService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts([FromQuery] string? category = null, [FromQuery] string? search = null)
    {
        try
        {
            IEnumerable<Product> products;

            if (!string.IsNullOrEmpty(search))
            {
                // Try ElasticSearch first, fallback to database search
                try
                {
                    var searchResults = await _searchService.SearchAsync<Product>("products", search);
                    if (searchResults.Any())
                    {
                        products = searchResults;
                    }
                    else
                    {
                        products = await _productRepository.SearchAsync(search);
                    }
                }
                catch
                {
                    products = await _productRepository.SearchAsync(search);
                }
            }
            else if (!string.IsNullOrEmpty(category))
            {
                products = await _productRepository.GetByCategoryAsync(category);
            }
            else
            {
                products = await _productRepository.GetAllAsync();
            }

            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                Category = p.Category,
                ImageUrl = p.ImageUrl
            });

            return Ok(productDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting products");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                Category = product.Category,
                ImageUrl = product.ImageUrl
            };

            return Ok(productDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting product {ProductId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto createProductDto)
    {
        try
        {
            var product = new Product
            {
                Name = createProductDto.Name,
                Description = createProductDto.Description,
                Price = createProductDto.Price,
                StockQuantity = createProductDto.StockQuantity,
                Category = createProductDto.Category,
                ImageUrl = createProductDto.ImageUrl
            };

            var createdProduct = await _productRepository.CreateAsync(product);

            // Index in ElasticSearch
            try
            {
                await _searchService.IndexDocumentAsync("products", createdProduct.Id.ToString(), createdProduct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to index product in ElasticSearch");
            }

            var productDto = new ProductDto
            {
                Id = createdProduct.Id,
                Name = createdProduct.Name,
                Description = createdProduct.Description,
                Price = createdProduct.Price,
                StockQuantity = createdProduct.StockQuantity,
                Category = createdProduct.Category,
                ImageUrl = createdProduct.ImageUrl
            };

            return CreatedAtAction(nameof(GetProduct), new { id = createdProduct.Id }, productDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProductDto>> UpdateProduct(int id, UpdateProductDto updateProductDto)
    {
        try
        {
            var existingProduct = await _productRepository.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            // Update only provided fields
            if (!string.IsNullOrEmpty(updateProductDto.Name))
                existingProduct.Name = updateProductDto.Name;
            if (!string.IsNullOrEmpty(updateProductDto.Description))
                existingProduct.Description = updateProductDto.Description;
            if (updateProductDto.Price.HasValue)
                existingProduct.Price = updateProductDto.Price.Value;
            if (updateProductDto.StockQuantity.HasValue)
                existingProduct.StockQuantity = updateProductDto.StockQuantity.Value;
            if (!string.IsNullOrEmpty(updateProductDto.Category))
                existingProduct.Category = updateProductDto.Category;
            if (!string.IsNullOrEmpty(updateProductDto.ImageUrl))
                existingProduct.ImageUrl = updateProductDto.ImageUrl;

            var updatedProduct = await _productRepository.UpdateAsync(existingProduct);

            // Check for low stock and send alert
            if (updatedProduct != null && updatedProduct.StockQuantity <= 10)
            {
                await _notificationService.SendProductLowStockAlertAsync(
                    updatedProduct.Id, 
                    updatedProduct.Name, 
                    updatedProduct.StockQuantity);
            }

            // Update in ElasticSearch
            try
            {
                await _searchService.IndexDocumentAsync("products", updatedProduct!.Id.ToString(), updatedProduct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update product in ElasticSearch");
            }

            var productDto = new ProductDto
            {
                Id = updatedProduct!.Id,
                Name = updatedProduct.Name,
                Description = updatedProduct.Description,
                Price = updatedProduct.Price,
                StockQuantity = updatedProduct.StockQuantity,
                Category = updatedProduct.Category,
                ImageUrl = updatedProduct.ImageUrl
            };

            return Ok(productDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product {ProductId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        try
        {
            var deleted = await _productRepository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            // Remove from ElasticSearch
            try
            {
                await _searchService.DeleteDocumentAsync("products", id.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to delete product from ElasticSearch");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product {ProductId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<string>>> GetCategories()
    {
        try
        {
            var products = await _productRepository.GetAllAsync();
            var categories = products.Select(p => p.Category).Distinct().ToList();
            return Ok(categories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting categories");
            return StatusCode(500, "Internal server error");
        }
    }
}
