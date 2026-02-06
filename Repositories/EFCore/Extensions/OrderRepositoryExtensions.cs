using Entities.Models;

namespace Repositories.EFCore.Extensions;

public static class OrderRepositoryExtensions
{
    public static IQueryable<Order> FilterByDate(this IQueryable<Order> query, DateTimeOffset date)
    {
        if (date == DateTimeOffset.MinValue)
            return query;
        return query
            .Where(oi => oi.CreatedDate <= date);
    }
    
    public static IQueryable<Order> Includes(this IQueryable<Order> query, string includes)
    {
        if (string.IsNullOrWhiteSpace(includes))
            return query;

        foreach (var include in includes.Split(','))
        {
            switch (include.Trim())
            {
                
            }
        }
        return query;
    }
}