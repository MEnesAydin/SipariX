using System.Text.RegularExpressions;
using AutoMapper;
using Entities.DataTransferObjects.Table;
using Entities.Exceptions;
using Entities.Models;
using Entities.RequestFeatures;
using Repositories.Contracts;
using Services.Contracts;


namespace Services;

public class TableManager : ITableService
{
    private readonly IRepositoryManager _manager;
    private readonly IMapper _mapper;

    public TableManager(IRepositoryManager manager, IMapper mapper)
    {
        _manager = manager;
        _mapper = mapper;
    }
    public async Task<IEnumerable<TableDto>> GetAllTables(TableParameters parameters, bool trackChanges)
    {
        var tables = await _manager.Table.GetAllTables(parameters, trackChanges);
   
        // Tabloları doğal sıralama ile sırala
        var sortedTables = tables.OrderBy(t => t.Name, new NaturalTableNameComparer());
   
        var tableDtos = sortedTables.Select(table => new TableDto
        {
            Id = table.Id,
            Name = table.Name,
            Status = table.Addition != null,
            AdditionCreatedDate = table.Addition?.CreatedDate ?? DateTimeOffset.MinValue,
            TotalPrice = table.Addition?.Orders?
                .SelectMany(order => order.OrderItems)
                .Sum(orderItem => orderItem.Product.Price * orderItem.Quantity) ?? 0,
            UserName = table.Addition?.User?.UserName,
            AdditionId = table.Addition?.Id ?? 0,
            RegionId = table.RegionId
        }).ToList();
   
        if (!tableDtos.Any())
            throw new NotFoundException("Masa bulunamadı");
   
        return tableDtos;
    }
    public async Task<TableDto> GetTableById(int id, bool trackChanges)
    {
        var table = await GetTableAndCheckExists(id, trackChanges);
        decimal total = 0;
        if (table.Addition != null)
        { 
            foreach (var order in table.Addition.Orders)
            {
                foreach (var orderItem in order.OrderItems)
                {
                    total += orderItem.Product.Price * orderItem.Quantity;
                }
            }
        }
        

        var tableDto = _mapper.Map<TableDto>(table);
        tableDto.TotalPrice = total;
        return tableDto;
    }

    public async Task<TableDto?> CreateTable(TableDtoForCreate tableDto)
    {
        var table = _manager.Table.CreateTable(_mapper.Map<Table>(tableDto));
        await _manager.Save();
        return _mapper.Map<TableDto>(table);
    }
    
    public async Task UpdateTable(int id, TableDtoForUpdate tableDto, bool trackChanges)
    {
        var table = await GetTableAndCheckExists(id, trackChanges);
        _mapper.Map(tableDto, table);
        await _manager.Save();
    }

    public async Task DeleteTable(int id, bool trackChanges)
    {
        var table = await GetTableAndCheckExists(id, trackChanges);
        _manager.Table.DeleteTable(table);
        await _manager.Save();
    }
    
    
    private async Task<Table> GetTableAndCheckExists(int id, bool trackChanges)
    {
        var table = await _manager.Table.GetTableById(id, trackChanges);
        /*
        if (table is null)
            throw new NotFoundException("İstenen masa bulunamadı");
        */

        return table;
    }
    
    private class NaturalTableNameComparer : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            if (x == null) return y == null ? 0 : -1;
            if (y == null) return 1;

            var xParts = SplitStringAndNumber(x);
            var yParts = SplitStringAndNumber(y);

            for (int i = 0; i < Math.Min(xParts.Length, yParts.Length); i++)
            {
                if (xParts[i] is int xNum && yParts[i] is int yNum)
                {
                    int numComparison = xNum.CompareTo(yNum);
                    if (numComparison != 0) return numComparison;
                }
                else if (xParts[i] is string xStr && yParts[i] is string yStr)
                {
                    int stringComparison = string.Compare(xStr, yStr, StringComparison.OrdinalIgnoreCase);
                    if (stringComparison != 0) return stringComparison;
                }
                else
                {
                    return xParts[i] is int ? 1 : -1;
                }
            }

            return xParts.Length.CompareTo(yParts.Length);
        }

        private object[] SplitStringAndNumber(string input)
        {
            return Regex.Matches(input, @"(\d+|\D+)")
                .Cast<Match>()
                .Select(m => 
                    int.TryParse(m.Value, out int num) ? (object)num : m.Value)
                .ToArray();
        }
    }
}