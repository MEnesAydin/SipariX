using AutoMapper;
using Entities.DataTransferObjects.Product;
using Entities.Models;
using Entities.RequestFeatures;
using Repositories.Contracts;
using Services.Contracts;

namespace Services;

public class ProductManager : IProductService
{
    private readonly IRepositoryManager _manager;
    private readonly IMapper _mapper;

    public ProductManager(IRepositoryManager manager, IMapper mapper)
    {
        _manager = manager;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProducts(ProductParameters parameters,bool trackChanges)
    {
        var products = await _manager
            .Product
            .GetAllPorducts(trackChanges);
        
        return _mapper.Map<List<ProductDto>>(products);
    }

    public async Task<ProductDto?> GetProductById(int id, bool trackChanges)
    {
        var product = await GetProductAndCheckExists(id, trackChanges);

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto?> CreateProduct(ProductDtoForCreate productDto)
    {
        var product = _manager.Product.CreateProduct(_mapper.Map<Product>(productDto));
        await _manager.Save();

        return _mapper.Map<ProductDto>(product);
    }

    public async Task UpdateProduct(int id, ProductDtoForUpdate productDto, bool trackChanges)
    {
        var product = await GetProductAndCheckExists(id, trackChanges);
        _mapper.Map(productDto, product);
        await _manager.Save();
    }

    public async Task DeleteProduct(int id, bool trackChanges)
    {
        var product = await GetProductAndCheckExists(id, trackChanges);
        _manager.Product.DeleteProduct(product);
        await _manager.Save();
    }
    
    private async Task<Product?> GetProductAndCheckExists(int id, bool trackChanges)
    {
        var product = await _manager.Product.GetProductById(id, trackChanges);
        /*
        if (product is null)
            throw new NotFoundException("İstenen masa bulunamadı");
        */

        return product;
    }
}