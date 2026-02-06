using Entities.DataTransferObjects.Order;
using Entities.RequestFeatures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.ActionFilters;
using Services.Contracts;

namespace Presentation.Controllers;

[ServiceFilter(typeof(LogFilterAttribute))]
[ApiController]
[Route("api/[controller]/[action]")]
public class OrderController : ControllerBase
{
    private readonly IServiceManager _service;

    public OrderController(IServiceManager service)
    {
        _service = service;
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpGet]
    public async Task<IActionResult> GetAllOrders([FromQuery] OrderParameters parameters)
    {
        var orders = await _service
            .OrderService
            .GetAllOrders(parameters,false);
        return Ok(orders);
    }
    [Authorize(Roles = "Admin,Cashier,Waiter,ChiefWaiter")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrderById([FromRoute(Name = "id")] int id)
    {
        var order = await _service.OrderService.GetOrderById(id, false);
        return Ok(order);
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrderDtoForCreate orderDto)
    {
        var order = await _service.OrderService.CreateOrder(orderDto);
        return StatusCode(201, order);
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute(Name = "id")] int id,
        [FromBody] OrderDtoForUpdate orderDto)
    {
        await _service.OrderService.UpdateOrder(id, orderDto,true);
        return NoContent();
    }
    [Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id)
    {
        await _service.OrderService.DeleteOrder(id,true);
        return NoContent();
    }
    
}