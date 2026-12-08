using Microsoft.EntityFrameworkCore;

namespace TBSCore.Infrastructure.Common;

public static class QueryableExtensions
{
    public static IQueryable<T> WithTracking<T>(this IQueryable<T> query, bool isTracking) where T : class =>
        isTracking ? query : query.AsNoTracking();
}