using ECommerce_BLL.DTOS;
using ECommerce_BLL.Services;
using ECommerce_DAL.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddProduct(Products productDto)
    {
        if (productDto == null) return BadRequest(new { status = 400, message = "Invalid product data." });

        await _productService.AddProductAsync(productDto);
        return Ok(new { status = 200, message = "Product added successfully." });
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts(int page = 1, int pageSize = 10, string? search = null)
    {
        var products = await _productService.GetProductsAsync(page, pageSize, search);
        return Ok(new { status = 200, data = products });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null) return NotFound(new { status = 404, message = $"Product with ID {id} not found." });

        return Ok(new { status = 200, data = product });
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateProduct(Products productDto)
    {
        await _productService.UpdateProductAsync(productDto);
        return Ok(new { status = 200, message = "Product updated successfully." });
    }

    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        await _productService.DeleteProductAsync(id);
        return Ok(new { status = 200, message = $"Product with ID {id} deleted successfully." });
    }

    [HttpGet("category/{category}")]
    public async Task<IActionResult> GetByCategory(string category)
    {
        var products = await _productService.GetProductsByCategoryAsync(category);
        return Ok(new { status = 200, data = products });
    }

}
