using Entities.Models;
using Entities.RequestFeatures;

namespace Repositories.Contracts;

public interface IBillRepository : IRepositoryBase<Bill>
{
    Task<PagedList<Bill>> GetAllBills(BillParameteres parameters,bool trackChanges);
    Task<Bill> GetBillById(int id, bool trackChanges);
    Task<Bill> GetBillByIdWithDetails(int id, bool trackChanges);
    Bill CreateBill(Bill bill);
    void UpdateBill(Bill bill);
    void DeleteBill(Bill bill);
}