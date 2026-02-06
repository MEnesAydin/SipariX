using Entities.DataTransferObjects.Region;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.ActionFilters;
using Services.Contracts;

namespace Presentation.Controllers;

[ServiceFilter(typeof(LogFilterAttribute))]
[ApiController]
[Route("api/[controller]/[action]")]
public class RegionController : ControllerBase
{
    private readonly IServiceManager _service;

    public RegionController(IServiceManager service)
    {
        _service = service;
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpGet]
    public async Task<IActionResult> GetAllRegions()
    {
        var regions = await _service
            .RegionService
            .GetAllRegions(false);
        return Ok(regions);
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRegionById([FromRoute(Name = "id")] int id)
    {
        var region = await _service.RegionService.GetRegionById(id, false);
        return Ok(region);
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RegionDtoForCreate regionDto)
    {
        var region = await _service.RegionService.CreateRegion(regionDto);
        
        return StatusCode(201, region);
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute(Name = "id")] int id,
        [FromBody] RegionDtoForUpdate regionDto)
    {
        await _service.RegionService.UpdateRegion(id, regionDto,true);
        return NoContent();
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id)
    {
        await _service.RegionService.DeleteRegion(id,true);
        return NoContent();
    }
}