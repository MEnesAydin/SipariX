using Entities.DataTransferObjects.Product;
using Entities.RequestFeatures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.ActionFilters;
using Services.Contracts;

namespace Presentation.Controllers;
[ServiceFilter(typeof(LogFilterAttribute))]
[ApiController]
[Route("api/[controller]/[action]")]
public class ProductController : ControllerBase
{
    private readonly IServiceManager _service;

    public ProductController(IServiceManager service)
    {
        _service = service;
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpGet]
    public async Task<IActionResult> GetAllProducts([FromQuery] ProductParameters parameters)
    {
        var products = await _service
            .ProductService
            .GetAllProducts(parameters,false);
        return Ok(products);
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductById([FromRoute(Name = "id")] int id)
    {
        var product = await _service.ProductService.GetProductById(id, false);
        return Ok(product);
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProductDtoForCreate productDto)
    {
        var product = await _service.ProductService.CreateProduct(productDto);
        return StatusCode(201, product);
    }
    [Authorize(Roles = "Admin,ChiefWaiter")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute(Name = "id")] int id,
        [FromBody] ProductDtoForUpdate productDto)
    {
        await _service.ProductService.UpdateProduct(id, productDto,true);
        return NoContent();
    }
    [Authorize(Roles = "Admin,ChiefWaiter")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id)
    {
        await _service.ProductService.DeleteProduct(id, true);
        return NoContent();
    }
}