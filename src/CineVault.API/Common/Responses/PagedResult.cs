using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Common.Responses;

// ЛР12, завдання 2. Спільна модель та вибірка сторінки результатів. Єгор Садковий.
public sealed record PagedResult<T>(List<T> Items, int Total, int Page, int PageSize)
{
    public static async Task<PagedResult<T>> ReadAsync<TSource>(IQueryable<TSource> query,
        int page, int pageSize, Func<List<TSource>, List<T>> map, CancellationToken cancellationToken)
    {
        var total = await query.CountAsync(cancellationToken);
        var offset = (page - 1L) * pageSize;
        var items = offset >= total
            ? []
            : map(await query.Skip((int)offset).Take(pageSize).ToListAsync(cancellationToken));
        return new(items, total, page, pageSize);
    }
}
