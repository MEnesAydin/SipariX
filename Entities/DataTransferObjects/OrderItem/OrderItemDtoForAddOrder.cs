namespace Entities.DataTransferObjects.OrderItem;

public record OrderItemDtoForAddOrder
{
    public int ProductId { get; init; }
    public int Quantity { get; init; }
    public string? Description { get; init; }
}