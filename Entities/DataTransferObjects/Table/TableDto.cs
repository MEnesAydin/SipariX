namespace Entities.DataTransferObjects.Table;

public class TableDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool Status { get; set; }
    public DateTimeOffset AdditionCreatedDate { get; set; }
    public decimal TotalPrice { get; set; }
    public string UserName { get; set; }
    public int AdditionId { get; set; }
    public int RegionId { get; set; }
}