using Entities.Models;
using Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;

namespace Repositories.EFCore;

public class AdditionRepository : RepositoryBase<Addition>, IAdditionRepository
{
    public AdditionRepository(RepositoryContext context) : base(context)
    {
    }

    public async Task<List<Addition>?> GetAllAdditions(AdditionParameters additionParameters,bool trackChanges)
    {
        var query = FindAll(trackChanges)
            .Include(a => a.Orders)
            .ThenInclude(o => o.OrderItems);
        var additions = await query.ToListAsync();

        return additions;
    }

    public async Task<Addition?> GetAditionById(int id, bool trackChanges) =>
        await FindByCondition(a => a.Id.Equals(id), trackChanges)
            .AsNoTrackingWithIdentityResolution()
            .Include(a => a.User)
            .Include(a => a.Orders)
            .ThenInclude(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .ThenInclude(p => p.Category)
            .Include(a => a.Orders)
            .ThenInclude(o => o.User)
            .Include(a => a.Qr)
            .SingleOrDefaultAsync();

    public async Task<bool> AdditionExists(int id) =>
        await FindByCondition(a => a.Id.Equals(id), trackChanges: false)
            .AnyAsync();
    public async Task<Addition?> GetAditionByTableId(int tableId, bool trackChanges) =>
        await FindByCondition(a => a.TableId.Equals(tableId), trackChanges)
            .SingleOrDefaultAsync();
    public Addition? CreateAdition(Addition addition) => Create(addition);

    public void UpdateAdition(Addition addition) => Update(addition);

    public void DeleteAdition(Addition? addition) => Delete(addition);
    
}