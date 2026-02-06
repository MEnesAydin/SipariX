namespace Entities.Models;

public class Category : BaseClass
{
    public string? Name { get; set; }
    
    public ICollection<Product>? Products { get; set; }
}