namespace Entities.DataTransferObjects.Category;

public record CategoryDtoForUpdate
{
    public int Id { get; init; }
    public string? Name { get; init; }
}