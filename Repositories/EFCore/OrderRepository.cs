using Entities.Models;
using Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using Repositories.EFCore.Extensions;

namespace Repositories.EFCore;

public class OrderRepository : RepositoryBase<Order>, IOrderRepository
{
    public OrderRepository(RepositoryContext context) : base(context)
    {
    }

    public async Task<List<Order>?> GetAllOrders(OrderParameters parameters,bool trackChanges)
    {
        var query =
            FindAll(trackChanges)
                .OrderBy(o => o.Id)
                .FilterByDate(parameters.Date)
                .Includes(parameters.Includes);
        
        var orders = await query.ToListAsync();

        return orders;
    }

    public async Task<List<Order>?> GetOrdersByWaiterId(string id,DateTimeOffset date, bool trackChanges)
    {
        if (date == DateTimeOffset.MinValue)
            date = DateTimeOffset.UtcNow.AddDays(-1);
        var query = FindAll(trackChanges)
            .OrderBy(o => o.Id)
            .Where(o => o.UserId == id)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FilterByDate(date);
        
        var orders = await query.ToListAsync();

        return orders;
    }
    public async Task<Order?> GetOrderById(int id, bool trackChanges) =>
        await FindByCondition(o => o.Id.Equals(id), trackChanges)
            .SingleOrDefaultAsync();

    public Order CreateOrder(Order order) => Create(order);

    public void UpdateOrder(Order order) => Update(order);

    public void DeleteOrder(Order? order) => Delete(order);

}