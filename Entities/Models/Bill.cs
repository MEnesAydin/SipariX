namespace Entities.Models;

public class Bill : BaseClass
{
    public decimal Total { get; set; }
    public string UserName { get; set; }
    public ICollection<BillOrder> BillOrders { get; set; }
}