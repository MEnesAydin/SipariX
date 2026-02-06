using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories.EFCore.Extensions;

public static class BillRepositoryExtensions
{
    public static IQueryable<Bill> FilterByDate(this IQueryable<Bill> query, DateTimeOffset startingDate,
        DateTimeOffset endDate)
    {
        return query
            .Where(b => b.CreatedDate >= startingDate && b.CreatedDate <= endDate);
    } 

    public static IQueryable<Bill> Includes(this IQueryable<Bill> query, string includes)
    {
        if (string.IsNullOrWhiteSpace(includes))
            return query;

        foreach (var include in includes.Split(','))
        {
            switch (include.Trim())
            {
                case "BillOrders":
                    query = query.Include(b => b.BillOrders);
                    break;
            }
        }
        return query;
    }
}