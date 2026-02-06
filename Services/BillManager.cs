using AutoMapper;
using Entities.DataTransferObjects.Bill;
using Entities.DataTransferObjects.BillOrder;
using Entities.Exceptions;
using Entities.Models;
using Entities.RequestFeatures;
using Repositories.Contracts;
using Services.Contracts;

namespace Services;

public class BillManager : IBillService
{
    private readonly IRepositoryManager _manager;
    private readonly IMapper _mapper;

    public BillManager(IRepositoryManager manager, IMapper mapper)
    {
        _manager = manager;
        _mapper = mapper;
    }


    public async Task<PagedList<BillDto>> GetAllBills(BillParameteres billParameteres)
    {
        var bills = await _manager.Bill.GetAllBills(billParameteres,false);
        var billDtos = _mapper.Map<List<BillDto>>(bills);
        return new PagedList<BillDto>(billDtos,bills.MetaData);
    }

    public async Task<List<BillOrderDto>> GetAllBillOrdersByBillId(int billId)
    {
        var billOrders = await _manager.BillOrder.GetAllBillOrdersByBillId(billId, false);
        
        return _mapper.Map<List<BillOrderDto>>(billOrders);
        
    }

    public async Task<BillDto> GetBillById(int id, bool trackChanges)
    {
        var bill = await GetBillAndCheckExists(id, trackChanges);
        return _mapper.Map<BillDto>(bill);
    }

    public async Task<BillDto> CreateBill(BillDtoForCreate billDto)
    {
        var bill = _manager.Bill.CreateBill(_mapper.Map<Bill>(billDto));
        await _manager.Save();
        return _mapper.Map<BillDto>(bill);
    }

    public async Task UpdateBill(int id, BillDtoForUpdate billDto, bool trackChanges)
    {
        var bill = await GetBillAndCheckExists(id, trackChanges);
        _mapper.Map(billDto, bill);
        await _manager.Save();
    }

    public async Task DeleteBill(int id)
    {
        var bill = await GetBillAndCheckExists(id, false);
        _manager.Bill.DeleteBill(bill);
        await _manager.Save();
    }
    
    private async Task<Bill> GetBillAndCheckExists(int id, bool trackChanges)
    {
        var bill = await _manager.Bill.GetBillById(id, trackChanges);
        
        if (bill is null)
            throw new NotFoundException("İstenen fiş bulunamadı");

        return bill;
    }
}