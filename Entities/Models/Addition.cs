using System.ComponentModel.DataAnnotations;

namespace Entities.Models;

public class Addition : BaseClass 
{
    public int TableId { get; set; }
    public Table? Table { get; set; }
    public Qr? Qr { get; set; }
    [MaxLength(256)]
    public string? UserId { get; set; } 
    public User? User { get; set; }
        
    public ICollection<Order>? Orders { get; set; }
}