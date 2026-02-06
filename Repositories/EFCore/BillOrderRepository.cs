using Entities.Models;
using Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using Repositories.EFCore.Extensions;

namespace Repositories.EFCore;

public class BillOrderRepository : RepositoryBase<BillOrder>, IBillOrderRepository
{
    public BillOrderRepository(RepositoryContext context) : base(context)
    {
    }

    public async Task<List<BillOrder>> GetAllBillOrders(BillOrderParameteres billOrderParameteres,bool trackChanges)
    {
        var billOrders = await FindAll(trackChanges)
            .Includes(billOrderParameteres.Includes)
            .OrderByDescending(bo => bo.CreatedDate)
            .ToListAsync();
        return billOrders;
    }
    

    public async Task<BillOrder> GetBillOrderById(int id, bool trackChanges) =>
        await FindByCondition(t => t.Id.Equals(id), trackChanges)
            .SingleOrDefaultAsync();

    public async Task<List<BillOrder>> GetAllBillOrdersByBillId(int billId, bool trackChanges)
    {
        var query = await FindAll(false)
            .Where(t => t.BillId.Equals(billId))
            .Include(bo => bo.BillOrderItems)
            .OrderByDescending(bo => bo.CreatedDate)
            .ToListAsync();
        
        return query;
    }
    public BillOrder CreateBillOrder(BillOrder billOrder) => Create(billOrder);
    public void UpdateBillOrder(BillOrder billOrder) => Update(billOrder);
    public void DeleteBillOrder(BillOrder billOrder) => Delete(billOrder);

    public async Task<List<BillOrder>> GetBillOrdersByWaiterName(string waiterName,DateTimeOffset date,bool trackChanges)
    {
        if (date == DateTimeOffset.MinValue)
            date = DateTimeOffset.UtcNow.AddDays(-1);
        var query = FindAll(trackChanges)
            .Where(t => t.UserName.Equals(waiterName))
            .Include(bo => bo.BillOrderItems);
        
        var billOrders = await query.ToListAsync();
        
        return billOrders;
    }
}