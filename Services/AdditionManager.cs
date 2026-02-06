using AutoMapper;
using Entities.DataTransferObjects.Addition;
using Entities.DataTransferObjects.Product;
using Entities.Exceptions;
using Entities.Models;
using Entities.RequestFeatures;
using Repositories.Contracts;
using Services.Contracts;

namespace Services;

public class AdditionManager : IAdditionService
{
    private readonly IRepositoryManager _manager;
    private readonly IMapper _mapper;

    public AdditionManager(IRepositoryManager manager, IMapper mapper)
    {
        _manager = manager;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AdditionDto>?> GetAllAdditions(AdditionParameters additionParameters,bool trackChanges)
    {
        var additions = await _manager
            .Addition
            .GetAllAdditions(additionParameters,trackChanges);
        
        return _mapper.Map<List<AdditionDto>>(additions);
    }
    
    public async Task<AdditionDto?> GetAdditionById(int id, bool trackChanges)
    {
        var addition = await _manager.Addition.GetAditionById(id, trackChanges);
        if (addition is null)
            throw new NotFoundException("istenen adisyon bulunamadı");
        var productDtoList = new List<ProductDtoForAddition>();
        decimal total = 0;
        foreach (var order in addition.Orders)
        { 
            foreach (var orderItem in order.OrderItems)
            {
                total += orderItem.Product.Price * orderItem.Quantity;
                var existingProduct = productDtoList
                    .FirstOrDefault(p => p.ProductId == orderItem.ProductId);
                if (existingProduct != null)
                {
                    existingProduct.Quantity += orderItem.Quantity;
                }
                else
                {
                    var productDto = new ProductDtoForAddition
                    {
                        ProductId = orderItem.ProductId,
                        ProductName = orderItem.Product?.Name,
                        UnitPrice = orderItem.Product.Price,
                        Quantity = orderItem.Quantity
                    };
                    productDtoList.Add(productDto);
                    
                }
            }
        }
        
        var additionDto = new AdditionDto
        {
            Id = addition.Id,
            Total = total,
            TableId = addition.TableId,
            UserId = addition.UserId,
            CreatedDate = addition.CreatedDate,
            Products = productDtoList
        };

        return additionDto;
    }

    public async Task<AdditionDetailedDto?> GetAdditionByIdWithDetails(int id, bool trackChanges)
    {
        var addition = await _manager.Addition.GetAditionById(id, trackChanges);
        if (addition is null)
            throw new NotFoundException("istenen adisyon bulunamadı");
        return _mapper.Map<AdditionDetailedDto>(addition);
    }
    
    public async Task<AdditionDto?> CreateAddition(string userId,AdditionDtoForCreate additionDto)
    {
        /*
        if (await _manager.Addition.CheckActiveAdditionByTableId(additionDto.TableId))
            throw new BadRequestException("Masada aktif bir adisyon var");
        */
        var tempAddition = _mapper.Map<Addition>(additionDto);
        tempAddition.UserId = userId;
        
        var addition = _manager.Addition.CreateAdition(tempAddition);
        await _manager.Save();
        return _mapper.Map<AdditionDto>(addition);
    }

    public async Task UpdateAddition(int id, AdditionDtoForUpdate aditionDto, bool trackChanges)
    {
        var addition = await GetAdditionAndCheckExists(id, trackChanges);
        _mapper.Map(aditionDto, addition);
        await _manager.Save();
    }

    public async Task DeleteAddition(int id, bool trackChanges)
    {
        var addition = await GetAdditionAndCheckExists(id, trackChanges);
        _manager.Addition.DeleteAdition(addition);
        await _manager.Save();
    }
    private async Task<Addition?> GetAdditionAndCheckExists(int id, bool trackChanges)
    {
        var addition = await _manager.Addition.GetAditionById(id, trackChanges);
        /*
        if (table is null)
            throw new NotFoundException("İstenen masa bulunamadı");
        */

        return addition;
    }
}