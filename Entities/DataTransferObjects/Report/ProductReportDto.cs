namespace Entities.DataTransferObjects.Report;

public class ProductReportDto
{
    public string? ProductName { get; set; }
    public int SalesQuantity { get; set; }
    public decimal SalesRevenue { get; set; } = 0;
}