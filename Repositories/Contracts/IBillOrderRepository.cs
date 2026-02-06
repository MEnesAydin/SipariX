using Entities.Models;
using Entities.RequestFeatures;

namespace Repositories.Contracts;

public interface IBillOrderRepository : IRepositoryBase<BillOrder>
{
    Task<List<BillOrder>> GetAllBillOrders(BillOrderParameteres billOrderParameteres, bool trackChanges);
    Task<BillOrder> GetBillOrderById(int id, bool trackChanges);
    BillOrder CreateBillOrder(BillOrder bill);
    void UpdateBillOrder(BillOrder bill);
    void DeleteBillOrder(BillOrder bill);
    Task<List<BillOrder>> GetBillOrdersByWaiterName(string waiterName, DateTimeOffset date, bool trackChanges);
    Task<List<BillOrder>> GetAllBillOrdersByBillId(int billId, bool trackChanges);
}