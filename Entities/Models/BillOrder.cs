using System.ComponentModel.DataAnnotations;

namespace Entities.Models;

public class BillOrder : BaseClass
{
    public decimal Total { get; set; }
    [MaxLength(256)]
    public string UserName { get; set; }
    
    public int BillId { get; set; }
    public Bill Bill { get; set; }
    
    public ICollection<BillOrderItem> BillOrderItems { get; set; }
}