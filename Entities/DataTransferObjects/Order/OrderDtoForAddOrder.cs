using Entities.DataTransferObjects.OrderItem;

namespace Entities.DataTransferObjects.Order;

public record OrderDtoForAddOrder
{
    public int AdditionId { get; init; }
    public int TableId { get; init; }
    public List<OrderItemDtoForAddOrder> Products { get; init; }
}