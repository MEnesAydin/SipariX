using Entities.Models;
using Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using Repositories.EFCore.Extensions;

namespace Repositories.EFCore;

public class OrderItemRepository : RepositoryBase<OrderItem>,IOrderItemRepository
{
    public OrderItemRepository(RepositoryContext context) : base(context)
    {
    }

    public async Task<List<OrderItem>?> GetAllOrderItems(OrderItemParameters parameters, bool trackChanges)
    {
        var query = FindAll(trackChanges)
            .Includes(parameters.Includes)
            .FilterByDate(parameters.Date);

        var orderItems = await query.ToListAsync();

        return orderItems;
    }

    public async Task<OrderItem?> GetOrderItemById(int id, bool trackChanges) =>
        await FindByCondition(oi => oi.Id.Equals(id), trackChanges)
            .SingleOrDefaultAsync();

    public OrderItem CreateOrderItem(OrderItem orderItem) => Create(orderItem);

    public void UpdateOrderItem(OrderItem orderItem) => Update(orderItem);

    public void DeleteOrderItem(OrderItem? orderItem) => Delete(orderItem);
    
}