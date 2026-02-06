using Entities.DataTransferObjects.OrderItem;
using Entities.DataTransferObjects.Waiter;

namespace Entities.DataTransferObjects.Order;

public record OrderDto
{
    public int Id { get; init; }
    public int WaiterId { get; init; }
    public DateTimeOffset CreatedDate { get; init; }
    public string UserName { get; init; }
    public List<OrderItemDto> OrderItems { get; init; }
}