using Entities.DataTransferObjects.Bill;
using Entities.DataTransferObjects.BillOrder;
using Entities.RequestFeatures;

namespace Services.Contracts;

public interface IBillService
{
    Task<PagedList<BillDto>> GetAllBills(BillParameteres billParameteres);
    Task<BillDto> GetBillById(int id,bool trackChanges);
    Task<BillDto> CreateBill(BillDtoForCreate billDto);
    Task UpdateBill(int id,BillDtoForUpdate billDto, bool trackChanges);
    Task<List<BillOrderDto>> GetAllBillOrdersByBillId(int billId);
    Task DeleteBill(int id);
}