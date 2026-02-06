using Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;

namespace Repositories.EFCore.Extensions;

public static class PaginationExtensions
{
    public static async Task<PagedList<T>> Pagination<T>(this IQueryable<T> query,
        int pageNumber,
        int pageSize)
    {
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        
        var metaData = new MetaData()
        {
            TotalCount = totalCount,
            PageSize = pageSize,
            CurrentPage = pageNumber,
            TotalPage = (int)Math.Ceiling(query.Count() / (double)pageSize)
        };

        return new PagedList<T>(items,metaData);
    }
}