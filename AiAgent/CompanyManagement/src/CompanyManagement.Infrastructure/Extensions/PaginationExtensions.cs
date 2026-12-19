using CompanyManagement.Common.Pagination;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Extensions;

public static class PaginationExtensions
{
    private const int MaxPageSize = 100;

    public static async Task<PagedList<T>> PaginateAsync<T>(
        this IQueryable<T> query,
        PageOptions options,
        CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(options.PageNumber, 1);
        var pageSize = Math.Clamp(options.PageSize, 1, MaxPageSize);

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min((long)(pageNumber - 1) * pageSize, int.MaxValue);
        var items = await query
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedList<T>(items, pageNumber, pageSize, totalCount);
    }
}
