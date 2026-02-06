namespace Entities.Models;

public class BillOrderItem : BaseClass
{
    public int Quantity { get; set; }
    public string ProductName { get; set; }
    public decimal ProductPrice { get; set; }
    public string CategoryName { get; set; }
    
    public int BillOrderId { get; set; }
    public BillOrder BillOrder { get; set; }
    
}