namespace Entities.Models;

public class Order : BaseClass 
{
    public int AdditionId { get; set; }
    public Addition? Addition { get; set; }

    public string? UserId { get; set; } = string.Empty;
    public User? User { get; set; }
        
    public ICollection<OrderItem>? OrderItems { get; set; }
}