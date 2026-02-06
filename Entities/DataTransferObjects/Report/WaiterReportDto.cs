namespace Entities.DataTransferObjects.Report;

public record WaiterReportDto
{
    public string? Name { get; init; }
    public decimal TotalSales { get; init; }
    public List<ProductReportDto> ProductReports { get; init; }
}