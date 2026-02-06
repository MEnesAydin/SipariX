using System.ComponentModel.DataAnnotations;

namespace Entities.Models;

public class Table : BaseClass
{
    [MaxLength(256)]
    public string Name { get; set; }
    public Addition Addition { get; set; }
    
    public int RegionId { get; set; }
    public Region Region { get; set; }
}