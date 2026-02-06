namespace Entities.Models;

public class Qr : BaseClass
{
    public Guid SecurityKey { get; set; }
    public DateTimeOffset ExpiryDate { get; set; }
    public int AdditionId { get; set; }
    public Addition? Addition { get; set; }
    //public int TableId { get; set; }
    //public Table? Table { get; set; }
    
}