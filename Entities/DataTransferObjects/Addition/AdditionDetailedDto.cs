using Entities.DataTransferObjects.Order;

namespace Entities.DataTransferObjects.Addition;

public class AdditionDetailedDto
{
    public int Id { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public List<OrderDto>? Orders { get; set; }
}