namespace Entities.Models;

public class BaseClass
{
    public int Id { get; set; }

    public DateTimeOffset CreatedDate { get; set; } = DateTime.UtcNow;
}