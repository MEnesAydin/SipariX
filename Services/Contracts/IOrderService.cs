using Entities.DataTransferObjects.Order;
using Entities.RequestFeatures;

namespace Services.Contracts;

public interface IOrderService
{
    Task<IEnumerable<OrderDto>?> GetAllOrders(OrderParameters parameters,bool trackChanges);
    Task<OrderDto?> GetOrderById(int id,bool trackChanges);
    Task<OrderDto?> CreateOrder(OrderDtoForCreate orderDto);
    Task UpdateOrder(int id,OrderDtoForUpdate orderDto, bool trackChanges);
    Task DeleteOrder(int id,bool trackChanges);
}