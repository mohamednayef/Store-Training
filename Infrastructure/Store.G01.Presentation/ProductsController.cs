using Microsoft.AspNetCore.Mvc;
using Store.G01.Services.Abstractions;

namespace Store.G01.Presentation;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IServiceManager _serviceManager) : ControllerBase
{
    [HttpGet] // GET: baseUrl/api/products
    public async Task<IActionResult> GetAllProducts()
    {
        var result = await _serviceManager.ProductService.GetAllProductAsync();
        if (result is null) return BadRequest(); // 400
        return Ok(result); // 200
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(int? id)
    {
        if (id is null) return BadRequest();
        var result = await _serviceManager.ProductService.GetProductByIdAsync(id.Value);
        if (result is null) return BadRequest(); // 400
        return Ok(result); // 200
    }
    
    [HttpGet("brands")]
    public async Task<IActionResult> GetAllBrandsAsync()
    {
        var result = await _serviceManager.ProductService.GetAllBrandsAsync();
        if (result is null) return BadRequest(); // 400
        return Ok(result); // 200
    }
    
    [HttpGet("types")]
    public async Task<IActionResult> GetAllTypesAsync()
    {
        var result = await _serviceManager.ProductService.GetAllTypesAsync();
        if (result is null) return BadRequest(); // 400
        return Ok(result); // 200
    }
    
    
    
}