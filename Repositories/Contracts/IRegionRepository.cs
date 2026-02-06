using Entities.Models;

namespace Repositories.Contracts;

public interface IRegionRepository : IRepositoryBase<Region>
{
    Task<List<Region>?> GetAllRegions(bool trackChanges);
    Task<Region> GetRegionById(int id, bool trackChanges);
    Region CreateRegion(Region region);
    void UpdateRegion(Region region);
    void DeleteRegion(Region? region);
}