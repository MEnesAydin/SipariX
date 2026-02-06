namespace Entities.RequestFeatures;

public class ProductReportParameters
{
    public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;
    public DateTime EndDate { get; set; } = DateTime.UtcNow.Date.AddDays(1);
}