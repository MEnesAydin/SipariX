using Entities.Models;

namespace Repositories.Contracts;

public interface ICategoryRepository : IRepositoryBase<Category>
{
    Task<List<Category>?> GetAllCategories(bool trackChanges);
    Task<Category?> GetCategoryById(int id, bool trackChanges);
    Category? CreateCategory(Category category);
    void UpdateCategory(Category category);
    void DeleteCategory(Category? category);
}
