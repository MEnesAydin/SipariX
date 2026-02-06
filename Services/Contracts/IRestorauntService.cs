using Entities.DataTransferObjects.Order;

namespace Services.Contracts;

public interface IRestorauntService
{
    Task AddOrder(string userId, OrderDtoForAddOrder orderDto);
    Task CheckOut(int id, bool trackChanges);
    Task CarryTheBill(int sourceTableId, int targetTableId);
    Task ChangeWaiter(int tableId, string userId);
}