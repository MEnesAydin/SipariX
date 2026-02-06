using Entities.DataTransferObjects.BillOrder;

namespace Entities.DataTransferObjects.Bill;

public class BillDto
{
    public int Id { get; set; }
    public decimal Total { get; set; }
    public string UserName { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public List<BillOrderDto> BillOrders { get; set; }
}