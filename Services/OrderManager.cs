using AutoMapper;
using Entities.DataTransferObjects.Order;
using Entities.Exceptions;
using Entities.Models;
using Entities.RequestFeatures;
using Repositories.Contracts;
using Services.Contracts;

namespace Services;

public class OrderManager : IOrderService
{
    private readonly IRepositoryManager _manager;
    private readonly IMapper _mapper;

    public OrderManager(IRepositoryManager manager, IMapper mapper)
    {
        _manager = manager;
        _mapper = mapper;
    }

    public async Task<IEnumerable<OrderDto>?> GetAllOrders(OrderParameters parameters,bool trackChanges)
    {
        var orders = await _manager
            .Order
            .GetAllOrders(parameters,trackChanges);
        
        return _mapper.Map<List<OrderDto>>(orders);
    }

    public async Task<OrderDto?> GetOrderById(int id, bool trackChanges)
    {
        var order = await GetOrderAndCheckExists(id, trackChanges);

        return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderDto?> CreateOrder(OrderDtoForCreate orderDto)
    {
        var order = _manager.Order.CreateOrder(_mapper.Map<Order>(orderDto));
        await _manager.Save();

        return _mapper.Map<OrderDto>(order);
    }

    public async Task UpdateOrder(int id, OrderDtoForUpdate orderDto, bool trackChanges)
    {
        var order = await GetOrderAndCheckExists(id, trackChanges);
        _mapper.Map(orderDto, order);
        await _manager.Save();
    }

    public async Task DeleteOrder(int id, bool trackChanges)
    {
        var order = await GetOrderAndCheckExists(id, trackChanges);
        _manager.Order.DeleteOrder(order);
        await _manager.Save();
    }
    
    
    private async Task<Order?> GetOrderAndCheckExists(int id, bool trackChanges)
    {
        var order = await _manager.Order.GetOrderById(id, trackChanges);
        
        if (order is null)
            throw new NotFoundException("İstenen sipariş bulunamadı");
        

        return order;
    }
}