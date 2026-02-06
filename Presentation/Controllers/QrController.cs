using Entities.DataTransferObjects.Qr;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.ActionFilters;
using Services.Contracts;

namespace Presentation.Controllers;
[Authorize]
[ServiceFilter(typeof(LogFilterAttribute))]
[ApiController]
[Route("api/[controller]/[action]")]
public class QrController : ControllerBase
{
    private readonly IServiceManager _service;

    public QrController(IServiceManager service)
    {
        _service = service;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllQrs()
    {
        var qrs = await _service
            .QrService
            .GetAllQrs(false);
        return Ok(qrs);
    }
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetQrById([FromRoute(Name = "id")] int id)
    {
        var qr = await _service.QrService.GetQrById(id, false);
        return Ok(qr);
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] QrDtoForCreate qrDto)
    {
        var qr = await _service.QrService.CreateQr(qrDto);
        
        return StatusCode(201, qr);
    }
    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute(Name = "id")] int id,
        [FromBody] QrDtoForUpdate qrDto)
    {
        await _service.QrService.UpdateQr(id, qrDto,true);
        return NoContent();
    }
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id)
    {
        await _service.QrService.DeleteQr(id,true);
        return NoContent();
    }
    
}