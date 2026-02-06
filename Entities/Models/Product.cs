using System.ComponentModel.DataAnnotations;

namespace Entities.Models;

public class Product : BaseClass
{
    [MaxLength(256)]
    public string? Name { get; set; }
    public decimal Price { get; set; }
    
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    
    
}