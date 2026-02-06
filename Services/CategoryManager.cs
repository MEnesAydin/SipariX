using AutoMapper;
using Entities.DataTransferObjects.Category;
using Entities.Exceptions;
using Entities.Models;
using Entities.RequestFeatures;
using Repositories.Contracts;
using Services.Contracts;

namespace Services;

public class  CategoryManager : ICategoryService
{
    private readonly IRepositoryManager _manager;
    private readonly IMapper _mapper;
    public CategoryManager(IRepositoryManager manager, IMapper mapper)
    {
        _manager = manager;
        _mapper = mapper;
    }

    public async Task<List<CategoryDto>?> GetAllCategories(CategoryParameters parameters,bool trackChanges)
    {
        var categories = await _manager
            .Category
            .GetAllCategories(trackChanges);

        return _mapper.Map<List<CategoryDto>>(categories);
    }

    public async Task<CategoryDto?> GetCategoryById(int categoryId, bool trackChanges)
    {
        var category = await GetCategoryAndCheckExists(categoryId, trackChanges);
        
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto?> CreateCategory(CategoryDtoForCreate categoryDto)
    {
        var category = _manager.Category.CreateCategory(_mapper.Map<Category>(categoryDto));
        await _manager.Save();

        return _mapper.Map<CategoryDto>(category);
    }
    

    public async Task UpdateCategory(int id, CategoryDtoForUpdate categoryDto, bool trackChanges)
    {
        var category = await GetCategoryAndCheckExists(id, trackChanges);
        _mapper.Map(categoryDto, category);
        await _manager.Save();
    }

    public async Task DeleteCategory(int id, bool trackChanges)
    {
        var category = await GetCategoryAndCheckExists(id, trackChanges);
        _manager.Category.DeleteCategory(category);
        await _manager.Save();
    }
    
    private async Task<Category?> GetCategoryAndCheckExists(int id, bool trackChanges)
    {
        var category = await _manager.Category.GetCategoryById(id, trackChanges);
        
        if (category is null)
            throw new NotFoundException("İstenen kategori bulunamadı");

        return category;
    }
}