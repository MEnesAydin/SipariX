namespace Entities.RequestFeatures;

public class OrderItemParameters
{
    public DateTimeOffset Date { get; set; }
    public string Includes { get; set; } = "";
}