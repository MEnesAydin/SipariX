using Entities.DataTransferObjects.Order;
using Entities.DataTransferObjects.Product;

namespace Entities.DataTransferObjects.Addition;

public class AdditionDto
{
    public int Id { get; set; }
    public decimal Total { get; set; }
    public int? TableId { get; set; }
    public string? UserId { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public List<ProductDtoForAddition>? Products { get; set; }
}