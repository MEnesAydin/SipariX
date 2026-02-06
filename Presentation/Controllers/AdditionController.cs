using System.Security.Claims;
using Entities.DataTransferObjects.Addition;
using Entities.RequestFeatures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Presentation.ActionFilters;
using Presentation.WebSocket;
using Services.Contracts;

namespace Presentation.Controllers;

[ServiceFilter(typeof(LogFilterAttribute))]
[ApiController]
[Route("api/[controller]/[action]")]
public class AdditionController : ControllerBase
{
    private readonly IServiceManager _service;
    private readonly IHubContext<TableHub> _hubContext;

    public AdditionController(IServiceManager service, IHubContext<TableHub> hubContext)
    {
        _service = service;
        _hubContext = hubContext;
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpGet]
    public async Task<IActionResult> GetAllAdditions([FromQuery] AdditionParameters additionParameters)
    {
        var additions = await _service
            .AdditionService
            .GetAllAdditions(additionParameters,false);
        return Ok(additions);
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAdditionById([FromRoute(Name = "id")] int id,
        [FromQuery] bool details = false)
    {
        if (details)
        {
            var addition = await _service.AdditionService.GetAdditionByIdWithDetails(id, false);
            return Ok(addition);
        }
        else
        {
            var addition = await _service.AdditionService.GetAdditionById(id,false);
            return Ok(addition);
        }    
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AdditionDtoForCreate additionDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            throw new UnauthorizedAccessException("kullanıcı bulunamadı");
        
        var addition = await _service.AdditionService.CreateAddition(userId,additionDto);
        await _hubContext.Clients.All.SendAsync("Masanın Durumu değişti",additionDto.TableId);
        return StatusCode(201, addition);
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute(Name = "id")] int id,
        [FromBody] AdditionDtoForUpdate additionDto)
    {
        await _service.AdditionService.UpdateAddition(id, additionDto,true);
        await _hubContext.Clients.All.SendAsync("Masanın Durumu değişti",additionDto.TableId);
        return NoContent();
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpDelete("{additionId:int}/{tableId:int}")]
    public async Task<IActionResult> Delete(
        [FromRoute(Name = "additionId")] int additionId,
        [FromRoute(Name = "tableId")] int tableId)
    {
        await _service.AdditionService.DeleteAddition(additionId, true);
        await _hubContext.Clients.All.SendAsync("Masanın Durumu Değişti", tableId);
        return NoContent();
    }
}