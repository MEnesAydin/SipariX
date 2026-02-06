using System.Security.Claims;
using Entities.DataTransferObjects.Order;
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
public class RestorauntController : ControllerBase
{
    private readonly IServiceManager _service;
    private readonly IHubContext<TableHub> _hubContext;
    
    public RestorauntController(IServiceManager service, IHubContext<TableHub> hubContext)
    {
        _service = service;
        _hubContext = hubContext;
    }
    [Authorize(Roles = "Admin,Waiter,ChiefWaiter")]
    [HttpPost]
    public async Task<IActionResult> AddOrder([FromBody] OrderDtoForAddOrder orderDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            throw new UnauthorizedAccessException("kullanıcı bulunamadı");
        await _service.RestorauntService.AddOrder(userId,orderDto);
        await _hubContext.Clients.All.SendAsync("Masanın Durumu değişti",orderDto.TableId);
        return StatusCode(201, null);
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpPut("{additionId:int}")]
    public async Task<IActionResult> CheckOut(
        [FromRoute(Name = "additionId")] int additionId, 
        [FromQuery(Name = "tableId")] int tableId)
    {
        await _service.RestorauntService.CheckOut(additionId, false);
        await _hubContext.Clients.All.SendAsync("Masanın Durumu değişti", tableId);
        return Ok();
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpPut("{sourceTableId:int}/carry-the-bill/{targetTableId:int}")]
    public async Task<IActionResult> CarryTheBill(
        [FromRoute(Name = "sourceTableId")] int sourceTableId, 
        [FromRoute(Name = "targetTableId")] int targetTableId)
    {
        await _service.RestorauntService.CarryTheBill(sourceTableId, targetTableId);
        await _hubContext.Clients.All.SendAsync("Masanın Durumu değişti",sourceTableId,targetTableId);
        return NoContent();
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpPut("{tableId:int}/change-waiter/{waiterId}")]
    public async Task<IActionResult> ChangeTableWaiter(
        [FromRoute(Name = "tableId")] int tableId, 
        [FromRoute(Name = "waiterId")] string waiterId)
    {
        await _service.RestorauntService.ChangeWaiter(tableId, waiterId);
        await _hubContext.Clients.All.SendAsync("Masanın Garsonu Değişti", tableId);
        return NoContent();
    }

    
}