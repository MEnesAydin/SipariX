using Entities.DataTransferObjects.Category;
using Entities.Models;
using Entities.RequestFeatures;

namespace Services.Contracts;

public interface ICategoryService
{
    Task<List<CategoryDto>?> GetAllCategories(CategoryParameters parameters,bool trackChanges);
    Task<CategoryDto?> GetCategoryById(int categoryId, bool trackChanges);
    Task<CategoryDto?> CreateCategory(CategoryDtoForCreate categoryDto);
    Task UpdateCategory(int id,CategoryDtoForUpdate categoryDto, bool trackChanges);
    Task DeleteCategory(int id,bool trackChanges);
}