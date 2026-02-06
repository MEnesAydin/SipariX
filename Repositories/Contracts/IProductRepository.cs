using Entities.Models;
using Entities.RequestFeatures;

namespace Repositories.Contracts;

public interface IProductRepository : IRepositoryBase<Product>
{
    Task<List<Product>?> GetAllPorducts(bool trackChanges);
    Task<Product?> GetProductById(int id, bool trackChanges);
    Product? CreateProduct(Product product);
    void UpdateProduct(Product product);
    void DeleteProduct(Product? product);
}