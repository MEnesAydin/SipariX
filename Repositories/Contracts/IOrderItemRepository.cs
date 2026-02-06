using Entities.Models;
using Entities.RequestFeatures;

namespace Repositories.Contracts;

public interface IOrderItemRepository : IRepositoryBase<OrderItem>
{
    Task<List<OrderItem>?> GetAllOrderItems(OrderItemParameters parameters,bool trackChanges);
    Task<OrderItem?> GetOrderItemById(int id, bool trackChanges);
    OrderItem CreateOrderItem(OrderItem orderItem);
    void UpdateOrderItem(OrderItem orderItem);
    void DeleteOrderItem(OrderItem? orderItem);
}