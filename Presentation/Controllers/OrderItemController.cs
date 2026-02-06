using Entities.DataTransferObjects.OrderItem;
using Entities.DataTransferObjects.Waiter;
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
public class OrderItemController : ControllerBase
{
    private readonly IServiceManager _service;
    private readonly IHubContext<TableHub> _hubContext;
    public OrderItemController(IServiceManager service, IHubContext<TableHub> hubContext)
    {
        _service = service;
        _hubContext = hubContext;
    }
    [Authorize(Roles = "Admin,Cashier,Waiter")]
    [HttpGet]
    public async Task<IActionResult> GetAllOrderItems([FromQuery] OrderItemParameters parameters)
    {
        var orderItems = await _service
            .OrderItemService
            .GetAllOrdemItems(parameters,false);
        return Ok(orderItems);
    }
    [Authorize(Roles = "Admin,Cashier,Waiter")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrderItemById([FromRoute(Name = "id")] int id)
    {
        var orderItem = await _service.OrderItemService.GetOrderItemById(id, false);
        return Ok(orderItem);
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrderItemDtoForCreate orderItemDto)
    {
        var orderItem = await _service.OrderItemService.CreateOrderItem(orderItemDto);
        return StatusCode(201, orderItem);
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute(Name = "id")] int id,
        [FromBody] OrderItemDtoForUpdate orderItemDto,
        [FromQuery(Name = "tableId")] int tableId)
    {
        await _service.OrderItemService.UpdateOrderItem(id, orderItemDto, true);
        await _hubContext.Clients.All.SendAsync("Masanın Durumu değişti", tableId);
        return NoContent();
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpDelete("{Id:int}")]
    public async Task<IActionResult> Delete(
        [FromRoute(Name = "Id")] int orderItemId, 
        [FromQuery(Name = "tableId")] int tableId)
    {
        await _service.OrderItemService.DeleteOrderItem(orderItemId, true);
        await _hubContext.Clients.All.SendAsync("Masanın Durumu değişti", tableId);
        return NoContent();
    }

}