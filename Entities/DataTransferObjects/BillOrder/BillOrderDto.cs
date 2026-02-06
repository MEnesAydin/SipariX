using Entities.DataTransferObjects.BillOrderItem;

namespace Entities.DataTransferObjects.BillOrder;

public class BillOrderDto
{
    public Decimal Total { get; set; }
    public String UserName { get; set; }
    public int BillId { get; set; }
    public List<BillOrderItemDto> BillOrderItems { get; set; }
}