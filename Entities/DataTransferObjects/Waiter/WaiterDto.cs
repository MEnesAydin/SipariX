namespace Entities.DataTransferObjects.Waiter;

public record WaiterDto
{
    public int Id { get; init; }
    public string? Name { get; init; }
}