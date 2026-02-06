using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;

namespace Repositories.EFCore;

public class ProductRepository : RepositoryBase<Product>,IProductRepository
{
    public ProductRepository(RepositoryContext context) : base(context)
    {
    }

    public async Task<List<Product>?> GetAllPorducts(bool trackChanges)
    {
        var query = FindAll(trackChanges);
        
        var products = await query.ToListAsync();

        return products;
    }

    public async Task<Product?> GetProductById(int id, bool trackChanges) =>
        await FindByCondition(t => t.Id.Equals(id), trackChanges)
            .SingleOrDefaultAsync();

    public Product? CreateProduct(Product product) => Create(product);

    public void UpdateProduct(Product product) => Update(product);

    public void DeleteProduct(Product? product) => Delete(product);
}