namespace Entities.DataTransferObjects.OrderItem;

public record OrderItemDtoForCreate
{
    public int Count { get; init; }
    public string Description { get; init; }
    public int OrderId { get; init; }
    public int WaiterId { get; init; }
    public int ProductId { get; init; }
}