namespace Entities.RequestFeatures;

public class OrderParameters
{
    public DateTimeOffset Date { get; set; }
    public string Includes { get; set; } = "";
}