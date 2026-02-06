using Entities.DataTransferObjects.Order;
using Entities.DataTransferObjects.Product;
using Entities.DataTransferObjects.Waiter;
using Entities.Models;

namespace Entities.DataTransferObjects.OrderItem;

public record OrderItemDto
{
    public int Id { get; init; }
    public int Quantity { get; init; }
    public string? Description { get; init; }
    public ProductDto Product { get; init; }
    
    public int OrderId { get; init; }
    
}