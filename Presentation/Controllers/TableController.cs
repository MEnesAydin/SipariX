using Entities.DataTransferObjects.Table;
using Entities.RequestFeatures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.ActionFilters;
using Services.Contracts;

namespace Presentation.Controllers;
[ServiceFilter(typeof(LogFilterAttribute))]
[ApiController]
[Route("api/[controller]/[action]")]
public class TableController : ControllerBase
{
    private readonly IServiceManager _service;

    public TableController(IServiceManager service)
    {
        _service = service;
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpGet]
    public async Task<IActionResult> GetAllTables([FromQuery] TableParameters parameters)
    {
        var tables = await _service
            .TableService
            .GetAllTables(parameters,false);
        return Ok(tables);
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTableById([FromRoute(Name = "id")] int id)
    {
        var table = await _service.TableService.GetTableById(id, false);
        return Ok(table);
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TableDtoForCreate tableDto)
    {
        var table = await _service.TableService.CreateTable(tableDto);
        return StatusCode(201, table);
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute(Name = "id")] int id,
        [FromBody] TableDtoForUpdate tableDto)
    {
        await _service.TableService.UpdateTable(id, tableDto,true);
        return NoContent();
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id)
    {
        await _service.TableService.DeleteTable(id,true);
        return NoContent();
    }
}