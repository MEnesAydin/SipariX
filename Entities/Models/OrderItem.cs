using System.ComponentModel.DataAnnotations;

namespace Entities.Models;

public class OrderItem : BaseClass
{
    public int Quantity { get; set; }
    [MaxLength(255)]
    public string? Description { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    
}