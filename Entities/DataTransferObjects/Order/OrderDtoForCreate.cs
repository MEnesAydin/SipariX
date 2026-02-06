namespace Entities.DataTransferObjects.Order;

public record OrderDtoForCreate
{
    public int AdditionId { get; init; }
    public int UserId { get; init; }
}