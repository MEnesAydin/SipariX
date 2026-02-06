using Entities.DataTransferObjects.Addition;
using Entities.RequestFeatures;

namespace Services.Contracts;

public interface IAdditionService
{
    Task<IEnumerable<AdditionDto>?> GetAllAdditions(AdditionParameters additionParameters,bool trackChanges);
    Task<AdditionDto?> GetAdditionById(int id,bool trackChanges);
    Task<AdditionDetailedDto?> GetAdditionByIdWithDetails(int id, bool trackChanges);
    Task<AdditionDto?> CreateAddition(string userId, AdditionDtoForCreate additionDto);
    Task UpdateAddition(int id,AdditionDtoForUpdate aditionDto, bool trackChanges);
    Task DeleteAddition(int id,bool trackChanges);
}