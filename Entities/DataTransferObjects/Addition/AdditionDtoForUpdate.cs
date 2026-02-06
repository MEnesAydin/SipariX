namespace Entities.DataTransferObjects.Addition;

public record AdditionDtoForUpdate
{
    public int TableId { get; init; }
    public int UserId { get; init; }
}