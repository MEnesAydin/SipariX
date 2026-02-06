namespace Entities.DataTransferObjects.Order;

public record OrderDtoForUpdate
{
    public decimal TotalPrice { get; init; }
    public bool Status { get; init; }
    public int TableId { get; init; }
}