using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;

namespace Repositories.EFCore;

public class CategoryRepository : RepositoryBase<Category>,ICategoryRepository
{
    public CategoryRepository(RepositoryContext context) : base(context)
    {
    }

    public async Task<List<Category>> GetAllCategories(bool trackChanges)
    {
        var query = FindAll(trackChanges);

        var categories = await query.ToListAsync();

        return categories;
    }

    public async Task<Category> GetCategoryById(int id, bool trackChanges) =>
        await FindByCondition(c => c.Id.Equals(id), trackChanges)
            .SingleOrDefaultAsync();

    public Category CreateCategory(Category category) => Create(category);

    public void UpdateCategory(Category category) => Update(category);

    public void DeleteCategory(Category? category) => Delete(category);
}