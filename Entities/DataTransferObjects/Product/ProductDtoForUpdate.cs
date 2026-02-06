namespace Entities.DataTransferObjects.Product;

public record ProductDtoForUpdate
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public decimal Price { get; init; }
    
    public int CategoryId { get; init; }
}