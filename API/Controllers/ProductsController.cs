using Application.DTOs;
using Application.Interfaces;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    /// <summary>
    /// Provides endpoints for managing products.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;
        private readonly ILogger<ProductsController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductsController"/> class.
        /// </summary>
        /// <param name="service">Service for handling product operations.</param>
        /// <param name="logger">Logger instance for recording application events.</param>
        public ProductsController(
            IProductService service,
            ILogger<ProductsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all available products.
        /// </summary>
        /// <returns>A list of all products.</returns>
        /// <response code="200">Returns the list of products.</response>
        [HttpGet(Name = "GetAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            _logger.LogInformation("Fetching all products.");

            var products = await _service.GetAllAsync();

            _logger.LogInformation("Fetched {Count} products.", products.Count());

            return Ok(new ApiResponse<IEnumerable<ProductResponseDto>>
            {
                Success = true,
                Message = "Products retrieved successfully.",
                Data = products
            });
        }

        /// <summary>
        /// Retrieves a product by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the product.</param>
        /// <returns>The requested product.</returns>
        /// <response code="200">Returns the requested product.</response>
        /// <response code="404">Product not found.</response>
        [HttpGet("{id}", Name = "GetProductById")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _service.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Product not found."
                });
            }

            return Ok(new ApiResponse<ProductResponseDto>
            {
                Success = true,
                Message = "Product retrieved successfully.",
                Data = product
            });
        }

        /// <summary>
        /// Creates a new product.
        /// </summary>
        /// <param name="dto">The product information to create.</param>
        /// <returns>The newly created product.</returns>
        /// <response code="201">Product created successfully.</response>
        /// <response code="400">Invalid product data.</response>
        [HttpPost(Name = "AddProduct")]
        public async Task<IActionResult> AddProduct(CreateProductDto dto)
        {
            var product = await _service.CreateAsync(dto);
            return CreatedAtAction(
    nameof(GetProductById),
    new { id = product.Id },
    new ApiResponse<ProductResponseDto>
    {
        Success = true,
        Message = "Product created successfully.",
        Data = product
    });
        }

        /// <summary>
        /// Updates an existing product.
        /// </summary>
        /// <param name="id">The unique identifier of the product.</param>
        /// <param name="dto">Updated product information.</param>
        /// <returns>No content if the update is successful.</returns>
        /// <response code="204">Product updated successfully.</response>
        /// <response code="404">Product not found.</response>
        [HttpPut("{id}", Name = "UpdateProduct")]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);

            if (!updated)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Product not found."
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Product updated successfully."
            });
        }

        /// <summary>
        /// Deletes a product by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the product.</param>
        /// <returns>No content if the deletion is successful.</returns>
        /// <response code="204">Product deleted successfully.</response>
        /// <response code="404">Product not found.</response>
        [HttpDelete("{id}", Name = "DeleteProduct")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Product not found."
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Product deleted successfully."
            });
        }
    }
}