using System.Security.Claims;
using Entities.DataTransferObjects.Category;
using Entities.RequestFeatures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.ActionFilters;
using Services.Contracts;

namespace Presentation.Controllers;

[ServiceFilter(typeof(LogFilterAttribute))]
[ApiController]
[Route("api/[controller]/[action]")]
public class CategoryController : ControllerBase
{
    private readonly IServiceManager _service;

    public CategoryController(IServiceManager service)
    {
        _service = service;
    }
    
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpGet]
    public async Task<IActionResult> GetCategories([FromQuery] CategoryParameters parameters)
    {
        var categories = await _service
            .CategoryService
            .GetAllCategories(parameters,false);
        
        return Ok(categories); 
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCategoryById([FromRoute(Name = "id")] int id)
    {
        var category = await _service.CategoryService.GetCategoryById(id, false);
        return Ok(category);
    }
    [Authorize(Roles = "Admin,Cashier,Waiter")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CategoryDtoForCreate categoryDto)
    {
        var category = await _service.CategoryService.CreateCategory(categoryDto);
        
        return StatusCode(201, category);
    }
    [Authorize(Roles = "Admin,ChiefWaiter")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute(Name = "id")] int id,
        [FromBody] CategoryDtoForUpdate categoryDto)
    {
        await _service.CategoryService.UpdateCategory(id, categoryDto,true);
        return NoContent();
    }
    [Authorize(Roles = "Admin,ChiefWaiter")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id)
    {
        await _service.CategoryService.DeleteCategory(id,true);
        return NoContent();
    }
}