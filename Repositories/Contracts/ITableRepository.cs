using Entities.Models;
using Entities.RequestFeatures;

namespace Repositories.Contracts;

public interface ITableRepository : IRepositoryBase<Table>
{
    Task<List<Table>> GetAllTables(TableParameters tableParameters,bool trackChanges);
    Task<Table> GetTableById(int id, bool trackChanges);
    Table CreateTable(Table table);
    void UpdateTable(Table table);
    void DeleteTable(Table table);
}