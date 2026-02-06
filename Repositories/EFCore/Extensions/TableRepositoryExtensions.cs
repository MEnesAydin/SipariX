using Entities.Models;
using Microsoft.EntityFrameworkCore;


namespace Repositories.EFCore.Extensions;

public static class TableRepositoryExtensions
{
    public static IQueryable<Table> RegionFilter(this IQueryable<Table> query, int regionId)
    {
        if (regionId == 0)
            return query;
        return query.Where(t => t.RegionId == regionId);
    }
    /*
    public static IQueryable<Table> Includes(this IQueryable<Table> query, string includes)
    {
        if (string.IsNullOrWhiteSpace(includes))
            return query;

        foreach (var include in includes.Split(','))
        {
            switch (include.Trim())
            {
                case "Product":
                    query = query.Include(t => t.);
                    break;
            }
        }
        return query;
    }
    */
}