using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories.EFCore.Extensions;

public static class BillOrderRepositoryExtensions
{
    public static IQueryable<BillOrder> Includes(this IQueryable<BillOrder> query, string includes)
    {
        if (string.IsNullOrWhiteSpace(includes))
            return query;

        foreach (var include in includes.Split(','))
        {
            switch (include.Trim())
            {
                case "BillOrderItems":
                    query = query.Include(bo => bo.BillOrderItems);
                    break;
            }
        }
        return query;
    }
}