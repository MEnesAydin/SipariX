using AutoMapper;
using Entities.DataTransferObjects.Addition;
using Entities.DataTransferObjects.Bill;
using Entities.DataTransferObjects.BillOrder;
using Entities.DataTransferObjects.BillOrderItem;
using Entities.DataTransferObjects.Category;
using Entities.DataTransferObjects.Order;
using Entities.DataTransferObjects.OrderItem;
using Entities.DataTransferObjects.Product;
using Entities.DataTransferObjects.Qr;
using Entities.DataTransferObjects.Region;
using Entities.DataTransferObjects.Table;
using Entities.DataTransferObjects.User;
using Entities.Models;

namespace CORE.Utilities.AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Addition, AdditionDto>().ReverseMap();
        CreateMap<AdditionDetailedDto, Addition>();
        CreateMap<Addition, AdditionDetailedDto>();
        CreateMap<AdditionDtoForCreate, Addition>();
        CreateMap<AdditionDtoForUpdate, Addition>();

        CreateMap<Bill, BillDto>();
        CreateMap<BillDto, Bill>();
        CreateMap<BillDtoForCreate, Bill>();

        CreateMap<BillOrder, BillOrderDto>().ReverseMap();
        CreateMap<BillOrderItem, BillOrderItemDto>().ReverseMap();
        
        CreateMap<Category, CategoryDto>().ReverseMap();
        CreateMap<CategoryDtoForCreate, Category>();
        CreateMap<CategoryDtoForUpdate, Category>();
        
        CreateMap<Order,OrderDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName));
        CreateMap<OrderDto, Order>();
        CreateMap<OrderDtoForCreate, Order>();
        CreateMap<OrderDtoForUpdate, Order>();
        CreateMap<OrderDtoForAddOrder, Order>();
        
        CreateMap<OrderItem, OrderItemDto>().ReverseMap();
        CreateMap<OrderItemDtoForCreate, OrderItem>();
        CreateMap<OrderItemDtoForUpdate, OrderItem>();

        CreateMap<Product, ProductDto>().ReverseMap();
        CreateMap<ProductDtoForCreate, Product>();
        CreateMap<ProductDtoForUpdate, Product>();

        CreateMap<Qr, QrDto>();
        CreateMap<QrDto, Qr>();

        CreateMap<Region, RegionDto>();
        CreateMap<RegionDto,Region>();
        CreateMap<RegionDtoForCreate, Region>();
        CreateMap<RegionDtoForUpdate, Region>();

        CreateMap<Table, TableDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Addition != null))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src =>
                src.Addition != null && src.Addition.User != null
                    ? src.Addition.User.UserName
                    : null)); 
        CreateMap<TableDtoForCreate, Table>();
        CreateMap<TableDtoForUpdate, Table>();
        
        CreateMap<UserForRegistrationDto, User>();
        CreateMap<UserDtoForUpdate, User>();
        CreateMap<User, UserDto>();
    }
}