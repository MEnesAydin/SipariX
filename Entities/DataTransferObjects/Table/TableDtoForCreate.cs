namespace Entities.DataTransferObjects.Table;

public record TableDtoForCreate
{
    public string  Name { get; init; }
    public int RegionId { get; init; }
}