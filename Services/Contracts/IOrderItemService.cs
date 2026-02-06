using Entities.DataTransferObjects.OrderItem;
using Entities.RequestFeatures;

namespace Services.Contracts;

public interface IOrderItemService
{
    Task<IEnumerable<OrderItemDto>?> GetAllOrdemItems(OrderItemParameters parameters,bool trackChanges);
    Task<OrderItemDto?> GetOrderItemById(int id,bool trackChanges);
    Task<OrderItemDto?> CreateOrderItem(OrderItemDtoForCreate orderItemDto);
    Task UpdateOrderItem(int id,OrderItemDtoForUpdate orderItemDto, bool trackChanges);
    Task DeleteOrderItem(int id,bool trackChanges);
}