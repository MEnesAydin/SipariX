namespace Entities.DataTransferObjects.Waiter;

public record WaiterDtoForUpdate
{
    public int Id { get; init; }
    public string? Name { get; init; }
}