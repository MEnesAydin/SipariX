namespace Entities.RequestFeatures;

public class BillParameteres : RequestParameters 
{
    public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;
    public DateTime EndDate { get; set; } = DateTime.UtcNow.Date.AddDays(1);
    public string Includes { get; set; }
}