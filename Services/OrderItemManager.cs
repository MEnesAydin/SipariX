using AutoMapper;
using Entities.DataTransferObjects.OrderItem;
using Entities.Models;
using Entities.RequestFeatures;
using Repositories.Contracts;
using Services.Contracts;

namespace Services;

public class OrderItemManager : IOrderItemService
{
    private readonly IRepositoryManager _manager;
    private readonly IMapper _mapper;

    public OrderItemManager(IRepositoryManager manager, IMapper mapper)
    {
        _manager = manager;
        _mapper = mapper;
    }

    public async Task<IEnumerable<OrderItemDto>> GetAllOrdemItems(OrderItemParameters parameters,bool trackChanges)
    {
        var orderItems = await _manager
            .OrderItem
            .GetAllOrderItems(parameters, trackChanges);
        
        return _mapper.Map<List<OrderItemDto>>(orderItems);
    }

    public async Task<OrderItemDto?> GetOrderItemById(int id, bool trackChanges)
    {
        var orderItem = await GetOrderItemAndCheckExists(id, trackChanges);

        return _mapper.Map<OrderItemDto>(orderItem);
    }

    public async Task<OrderItemDto?> CreateOrderItem(OrderItemDtoForCreate orderItemDto)
    {
        var orderItem = _manager.OrderItem.CreateOrderItem(_mapper.Map<OrderItem>(orderItemDto));
        await _manager.Save();

        return _mapper.Map<OrderItemDto>(orderItem);
    }

    public async Task UpdateOrderItem(int id, OrderItemDtoForUpdate orderItemDto, bool trackChanges)
    {
        var orderItem = await GetOrderItemAndCheckExists(id, trackChanges);
        _mapper.Map(orderItemDto, orderItem);
        await _manager.Save();
    }

    public async Task DeleteOrderItem(int id, bool trackChanges)
    {
        var orderItem = await GetOrderItemAndCheckExists(id, trackChanges);
        _manager.OrderItem.DeleteOrderItem(orderItem);
        await _manager.Save();
    }

    
    private async Task<OrderItem?> GetOrderItemAndCheckExists(int id, bool trackChanges)
    {
        var orderItem = await _manager.OrderItem.GetOrderItemById(id, trackChanges);
        /*
        if (table is null)
            throw new NotFoundException("İstenen masa bulunamadı");
        */

        return orderItem;
    }
}