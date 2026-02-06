using Entities.DataTransferObjects.Waiter;
using Entities.RequestFeatures;

namespace Services.Contracts;

public interface IWaiterService
{
    Task<IEnumerable<WaiterDto>?> GetAllWaiters(WaiterParameters parameters,bool trackChanges);
    Task<WaiterDto?> GetWaiterById(int id,bool trackChanges);
    Task<WaiterDto?> CreateWaiter(WaiterDtoFotCreate waiterDto);
    Task UpdateWaiter(int id,WaiterDtoForUpdate waiterDto, bool trackChanges);
    Task DeleteWaiter(int id,bool trackChanges);
}