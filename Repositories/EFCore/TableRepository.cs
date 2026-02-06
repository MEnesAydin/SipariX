using Entities.DataTransferObjects.Table;
using Entities.Models;
using Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using Repositories.EFCore.Extensions;

namespace Repositories.EFCore;

public class TableRepository : RepositoryBase<Table>, ITableRepository
{
    public TableRepository(RepositoryContext context) : base(context)
    {
    }

    public async Task<List<Table>> GetAllTables(TableParameters tableParameters,bool trackChanges)
    {
        var tables = await FindAll(trackChanges)
            .Include(t => t.Addition)
            .ThenInclude(a => a.User)
            .Include(t => t.Addition)
            .ThenInclude(a => a.Orders)
            .ThenInclude(O => O.OrderItems)
            .ThenInclude(Oi => Oi.Product)
            .OrderBy(t => t.Name)
            .RegionFilter(tableParameters.RegionId)
            .ToListAsync();

        return tables;
    }

    public async Task<int> GetTableCount()
    {
        return await FindAll(false).CountAsync();
    }

    public async Task<int> GetActiveTableCount()
    {
        return await FindAll(false)
            .Where(t => t.Addition != null)
            .CountAsync();
    }

    /*
    public async Task<decimal> TotalAmountOfAllActiveTables()
    {
        
    }
    */

    public async Task<Table> GetTableById(int id, bool trackChanges) =>
        await FindByCondition(t => t.Id.Equals(id), trackChanges)
            .Include(t => t.Addition)
            .ThenInclude(a => a.User)
            .Include(t => t.Addition)
            .ThenInclude(a => a.Orders)
            .ThenInclude(O => O.OrderItems)
            .ThenInclude(oi => oi.Product)
            .SingleOrDefaultAsync();

    public Table? CreateTable(Table table) => Create(table);
    public void UpdateTable(Table table) => Update(table);
    public void DeleteTable(Table? table) => Delete(table);

    
}