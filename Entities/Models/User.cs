using Microsoft.AspNetCore.Identity;

namespace Entities.Models;

public class User : IdentityUser
{
    public String Name { get; set; }
    public String LastName { get; set; }
    public String RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }
    
    public ICollection<Addition> Additions { get; set; }
    public ICollection<Order> Orders { get; set; }
    
}