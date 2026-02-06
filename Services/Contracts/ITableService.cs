using Entities.DataTransferObjects.Table;
using Entities.Models;
using Entities.RequestFeatures;

namespace Services.Contracts;

public interface ITableService
{
    Task<IEnumerable<TableDto>> GetAllTables(TableParameters tableParameters,bool trackChanges);
    Task<TableDto?> GetTableById(int id,bool trackChanges);
    Task<TableDto?> CreateTable(TableDtoForCreate tableDto);
    Task UpdateTable(int id,TableDtoForUpdate tableDto, bool trackChanges);
    Task DeleteTable(int id,bool trackChanges);

}