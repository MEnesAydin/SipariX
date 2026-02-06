namespace Entities.DataTransferObjects.OrderItem;

public record OrderItemDtoForUpdate
{
    public int Id { get; init; }
    public int Quantity { get; set; }
    public string? Description { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
}