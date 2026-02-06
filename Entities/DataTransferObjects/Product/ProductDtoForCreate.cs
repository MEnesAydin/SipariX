namespace Entities.DataTransferObjects.Product;

public record ProductDtoForCreate
{
    public string? Name { get; init; }
    public decimal Price { get; init; }
    
    public int CategoryId { get; init; }
}