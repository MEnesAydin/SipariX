using Entities.Models;
using Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using Repositories.EFCore.Extensions;

namespace Repositories.EFCore;

public class BillOrderItemRepository : RepositoryBase<BillOrderItem>,IBillOrderItemRepository
{
    public BillOrderItemRepository(RepositoryContext context) : base(context)
    {
    }

    public async Task<List<BillOrderItem>> GetAllBillOrderItems(BillOrderItemsParameters parameters,bool trackChanges)
    {
        var billOrderItems = await FindAll(trackChanges)
            .FilterByDate(parameters.StartDate, parameters.EndDate)
            .ToListAsync();
        return billOrderItems;
    }

    public async Task<BillOrderItem> GetBillOrderItemById(int id, bool trackChanges) =>
        await FindByCondition(t => t.Id.Equals(id), trackChanges)
            .SingleOrDefaultAsync();

    public BillOrderItem CreateBillOrderItem(BillOrderItem billOrderItem) => Create(billOrderItem);
    public void UpdateBillOrderItem(BillOrderItem billOrderItem) => Update(billOrderItem);
    public void DeleteBillOrderItem(BillOrderItem billOrderItem) => Delete(billOrderItem);
}