using Entities.DataTransferObjects.Product;
using Entities.RequestFeatures;

namespace Services.Contracts;

public interface IProductService
{
    Task<IEnumerable<ProductDto>?> GetAllProducts(ProductParameters parameters,bool trackChanges);
    Task<ProductDto?> GetProductById(int id,bool trackChanges);
    Task<ProductDto?> CreateProduct(ProductDtoForCreate productDto);
    Task UpdateProduct(int id,ProductDtoForUpdate productDto, bool trackChanges);
    Task DeleteProduct(int id,bool trackChanges);
}