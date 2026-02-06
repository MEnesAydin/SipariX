using Entities.Models;
using Entities.RequestFeatures;

namespace Repositories.Contracts;

public interface IOrderRepository : IRepositoryBase<Order>
{
    Task<List<Order>?> GetAllOrders(OrderParameters parameters,bool trackChanges);
    Task<List<Order>?> GetOrdersByWaiterId(string id, DateTimeOffset date, bool trackChanges);
    Task<Order?> GetOrderById(int id, bool trackChanges);
    Order CreateOrder(Order order);
    void UpdateOrder(Order order);
    void DeleteOrder(Order? order);
}