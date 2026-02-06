using System.Text.Json;
using Entities.DataTransferObjects.Bill;
using Entities.RequestFeatures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace Presentation.Controllers;

[Authorize(Roles = "Admin,Cashier,ChiefWaiter")]
[ApiController]
[Route("api/[controller]/[action]")]
public class BillController : ControllerBase
{
    private readonly IServiceManager _service;

    public BillController(IServiceManager service)
    {
        _service = service;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllBills([FromQuery] BillParameteres billParameteres)
    {
        var bills = await _service
            .BillService
            .GetAllBills(billParameteres);
        
        Response.Headers["X-Pagination"] = JsonSerializer.Serialize(bills.MetaData);
        return Ok(bills);
    }

   
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetBillById(int id)
    {
        var bill = await _service
            .BillService
            .GetBillById(id,false);
        return Ok(bill);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAllBillOrdersByBillId(int id)
    {
        var bills = await _service
            .BillService
            .GetAllBillOrdersByBillId(id);

        return Ok(bills);
    }
    [HttpPost]
    public async Task<IActionResult> CreateBill(BillDtoForCreate billDtoForCreate)
    {
        var bill = await _service.BillService.CreateBill(billDtoForCreate);
        return StatusCode(201, bill);
    }
 
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id)
    {
        await _service.BillService.DeleteBill(id);
        return NoContent();
    }
}