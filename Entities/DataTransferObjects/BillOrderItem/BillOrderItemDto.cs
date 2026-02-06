using Entities.Models;

namespace Entities.DataTransferObjects.BillOrderItem;

public class BillOrderItemDto : BaseClass
{
    public int Quantity { get; set; }
    public string ProductName { get; set; }
    public decimal ProductPrice { get; set; }
    public string CategoryName { get; set; }
    
    public int BillOrderId { get; set; }
}