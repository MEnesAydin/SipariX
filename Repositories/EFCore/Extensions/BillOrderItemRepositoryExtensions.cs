using Entities.Models;

namespace Repositories.EFCore.Extensions;

public static class BillOrderItemRepositoryExtensions
{
    public static IQueryable<BillOrderItem> FilterByDate(this IQueryable<BillOrderItem> query,DateTimeOffset startingDate,
        DateTimeOffset endDate )
    {
        if (startingDate != DateTimeOffset.MinValue && endDate != DateTimeOffset.MinValue)
        {
            return query
                .Where(b => b.CreatedDate >= startingDate && b.CreatedDate <= endDate);
        }

        return query;
    } 
}