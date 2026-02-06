using Entities.Models;
using Entities.RequestFeatures;

namespace Repositories.Contracts;

public interface IAdditionRepository : IRepositoryBase<Addition>
{
    Task<List<Addition>?> GetAllAdditions(AdditionParameters additionParameters,bool trackChanges);
    Task<Addition?> GetAditionById(int id, bool trackChanges);
    Task<bool> AdditionExists(int id);
    Task<Addition?> GetAditionByTableId(int tableId, bool trackChanges);
    Addition? CreateAdition(Addition addition);
    void UpdateAdition(Addition addition);
    void DeleteAdition(Addition? addition);
}