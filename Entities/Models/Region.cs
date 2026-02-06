using System.ComponentModel.DataAnnotations;

namespace Entities.Models;

public class Region : BaseClass
{
     [MaxLength(256)]
     public string Name { get; set; }
     
     public ICollection<Table> Tables { get; set; }
}