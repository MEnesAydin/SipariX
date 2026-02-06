namespace Entities.DataTransferObjects.Table;

public record TableDtoForUpdate
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public int RegionId { get; init; }
}