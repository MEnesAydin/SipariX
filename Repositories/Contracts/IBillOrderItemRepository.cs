using Entities.Models;
using Entities.RequestFeatures;

namespace Repositories.Contracts;

public interface IBillOrderItemRepository : IRepositoryBase<BillOrderItem>
{
    Task<List<BillOrderItem>> GetAllBillOrderItems(BillOrderItemsParameters parameteres, bool trackChanges);
    Task<BillOrderItem> GetBillOrderItemById(int id, bool trackChanges);
    BillOrderItem CreateBillOrderItem(BillOrderItem billOrderItem);
    void UpdateBillOrderItem(BillOrderItem billOrderItem);
    void DeleteBillOrderItem(BillOrderItem? billOrderItem);
}