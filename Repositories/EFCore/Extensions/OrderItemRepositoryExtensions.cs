using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories.EFCore.Extensions;

public static class OrderItemRepositoryExtensions
{
    public static IQueryable<OrderItem> Includes(this IQueryable<OrderItem> query, string includes)
    {
        if (string.IsNullOrWhiteSpace(includes))
            return query;

        foreach (var include in includes.Split(','))
        {
            switch (include.Trim())
            {
                case "Product":
                    query = query.Include(oi => oi.Product);
                    break;
            }
        }
        return query;
    }


    public static IQueryable<OrderItem> FilterByDate(this IQueryable<OrderItem> query, DateTimeOffset date)
    {
        if (date == DateTimeOffset.MinValue)
            return query;
        return query
            .Where(oi => oi.CreatedDate <= date);
    }
}