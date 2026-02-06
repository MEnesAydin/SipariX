using Entities.RequestFeatures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.ActionFilters;
using Services.Contracts;

namespace Presentation.Controllers;
[Authorize(Roles = "Admin")]
[ServiceFilter(typeof(LogFilterAttribute))]
[ApiController]
[Route("api/[controller]/[action]")]
public class ReportController : ControllerBase
{
    private readonly IServiceManager _service;

    public ReportController(IServiceManager service)
    {
        _service = service;
    }
    [HttpGet]
    public async Task<IActionResult> GetGeneralReport()
    {
        var report = await _service.ReportService.GetGeneralReport();
        return Ok(report);
    }
    
    [HttpGet]
    public async Task<IActionResult> GetProductReport([FromQuery] ProductReportParameters parameters)
    {
        var report = await _service.ReportService.GetProductReport(parameters);
        return Ok(report);
    }

    [HttpGet("{name}")]
    public async Task<IActionResult> GetWaiterReport([FromRoute] string name, [FromQuery] DateTimeOffset date)
    {
        var report = await _service.ReportService.GetWaiterReport(name, date);
        if (report == null)
        {
            return NotFound($"No report found for waiter: {name} on date: {date}");
        }
        return Ok(report);
    }

}