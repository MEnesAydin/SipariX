using Entities.Models;
using Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using Repositories.EFCore.Extensions;

namespace Repositories.EFCore;

public class BillRepository : RepositoryBase<Bill>,IBillRepository
{
    public BillRepository(RepositoryContext context) : base(context)
    {
    }
    
    public async Task<PagedList<Bill>> GetAllBills(BillParameteres parameters,bool trackChanges)
    {
        var query = FindAll(trackChanges)
            .OrderByDescending(b => b.CreatedDate)
            .FilterByDate(parameters.StartDate,parameters.EndDate);

        var result = await query
            .Pagination(parameters.PageNumber, parameters.PageSize);

        return result;
    }

    public async Task<Bill> GetBillById(int id, bool trackChanges)
    {
        var bill = await FindByCondition(b => b.Id.Equals(id), trackChanges)
            .Include(b => b.BillOrders)
            .ThenInclude(bo => bo.BillOrderItems)
            .SingleOrDefaultAsync();

        return bill;
    }

    public async Task<Bill> GetBillByIdWithDetails(int id, bool trackChanges) =>
        await FindByCondition(b => b.Id.Equals(id), trackChanges)
            .Include(b => b.BillOrders)
            .ThenInclude(bo => bo.BillOrderItems)
            .SingleOrDefaultAsync();
    public Bill CreateBill(Bill bill) => Create(bill);
    public void UpdateBill(Bill bill) => Update(bill);
    public void DeleteBill(Bill bill) => Delete(bill);
}