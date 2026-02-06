using Entities.DataTransferObjects.Category;
using Entities.DataTransferObjects.Region;
using Entities.RequestFeatures;

namespace Services.Contracts;

public interface IRegionService
{
    Task<List<RegionDto>?> GetAllRegions(bool trackChanges);
    Task<RegionDto?> GetRegionById(int id, bool trackChanges);
    Task<RegionDto?> CreateRegion(RegionDtoForCreate regionDto);
    Task UpdateRegion(int id,RegionDtoForUpdate regionDto, bool trackChanges);
    Task DeleteRegion(int id,bool trackChanges);
}