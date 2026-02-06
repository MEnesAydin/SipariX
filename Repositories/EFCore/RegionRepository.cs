using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;

namespace Repositories.EFCore;

public class RegionRepository : RepositoryBase<Region>, IRegionRepository
{
    public RegionRepository(RepositoryContext context) : base(context)
    {
    }
    
    public async Task<List<Region>> GetAllRegions(bool trackChanges)
    {
        var query = FindAll(trackChanges);

        var regions = await query.ToListAsync();

        return regions;
    }

    public async Task<Region?> GetRegionById(int id, bool trackChanges) =>
        await FindByCondition(r => r.Id.Equals(id), trackChanges)
            .SingleOrDefaultAsync();

    public Region CreateRegion(Region region) => Create(region);

    public void UpdateRegion(Region region) => Update(region);

    public void DeleteRegion(Region region) => Delete(region);
}