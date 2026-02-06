using AutoMapper;
using Entities.DataTransferObjects.Order;
using Entities.Exceptions;
using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Repositories.Contracts;
using Services.Contracts;

namespace Services;

public class RestorauntManager : IRestorauntService
{
    private readonly IRepositoryManager _manager;
    private readonly IMapper _mapper;
    private readonly UserManager<User> _userManager;
    
    public RestorauntManager(IRepositoryManager manager, IMapper mapper, UserManager<User> userManager)
    {
        _manager = manager;
        _mapper = mapper;
        _userManager = userManager;
    }
    public async Task AddOrder(string userId,OrderDtoForAddOrder orderDto)
    {
        if (!await _manager.Addition.AdditionExists(orderDto.AdditionId))
            throw new NotFoundException("Adisyon bulunamadı");
        var order = new Order()
        {
            AdditionId = orderDto.AdditionId,
            UserId = userId,
            OrderItems = new List<OrderItem>()
        };

        foreach (var product in orderDto.Products)
        {  
            var orderItem = new OrderItem()
            {
                ProductId = product.ProductId,
                Quantity = product.Quantity,
            };
            order.OrderItems.Add(orderItem);
        }
        _manager.Order.CreateOrder(order);
        
        await _manager.Save();
    }
    
    public async Task<OrderDto> CreateOrderForCustomer(OrderDtoForAddOrder orderDto)
    {
        if (!await _manager.Addition.AdditionExists(orderDto.AdditionId))
            throw new NotFoundException("Adisyon bulunamadı");
        return null;
    }
    
    public async Task CheckOut(int id, bool trackChanges)
    {
        var addition = await _manager.Addition.GetAditionById(id, false);
        if (addition is null)
            throw new NotFoundException("Geçerli adisyon bulunamadı");
    
        var bill = new Bill()
        {
            Total = 0,
            UserName = addition.User.UserName,
            BillOrders = new List<BillOrder>()
        };
    
        foreach (var order in addition.Orders)
        {
            var billOrder = new BillOrder()
            {
                Total = 0,
                UserName = order.User.UserName,
                BillOrderItems = new List<BillOrderItem>(),
                Bill = bill
            };
        
            foreach (var orderItem in order.OrderItems)
            {
                var billOrderItem = new BillOrderItem()
                {
                    Quantity = orderItem.Quantity,
                    ProductName = orderItem.Product.Name,
                    ProductPrice = orderItem.Product.Price,
                    CategoryName = orderItem.Product.Category.Name,
                    BillOrder = billOrder,
                };
            
                billOrder.BillOrderItems.Add(billOrderItem);
                billOrder.Total += orderItem.Product.Price * orderItem.Quantity;
            }

            bill.BillOrders.Add(billOrder);
            bill.Total += billOrder.Total;
        }
        
        _manager.BillOrderItem.CreateRange(bill.BillOrders.SelectMany(bo => bo.BillOrderItems));
        _manager.BillOrder.CreateRange(bill.BillOrders);
        _manager.Bill.CreateBill(bill);
        _manager.Addition.DeleteAdition(addition);
        await _manager.Save();
    }

    public async Task CarryTheBill(int sourceTableId, int targetTableId)
    {
        var sourceTable = await _manager.Table.GetTableById(sourceTableId, true);
        var targetTable = await _manager.Table.GetTableById(targetTableId, true);
        
        if (targetTable is null || sourceTable is null)
            throw new NotFoundException("masa bulunamadı");
        if (targetTable.Addition != null)
            throw new BadRequestException("Masa dolu");

        var addition = await _manager.Addition.GetAditionByTableId(sourceTable.Id, true);
        if (addition is null)
            throw new NotFoundException("adisyon bulunamadı");
        addition.TableId = targetTable.Id;

        await _manager.Save();
    }

    public async Task ChangeWaiter(int tableId, string userId)
    {
        var table = await _manager.Table.GetTableById(tableId, true);
        if (table is null)
            throw new NotFoundException("masa bulunamadı");
        var waiter = await _userManager.FindByIdAsync(userId);
        if (waiter is null)
            throw new NotFoundException("kullanıcı bulunamadı");
        
        table.Addition.UserId = waiter.Id;
        await _manager.Save();
    }
    
    
    

}