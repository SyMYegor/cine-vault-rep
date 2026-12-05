using Microsoft.EntityFrameworkCore;
using CineVault.Application.DTOs.Responses;

namespace CineVault.Infrastructure.Persistence;

// ЛР12, завдання 2. Спільна модель та вибірка сторінки результатів. Єгор Садковий.
internal static class PagedQuery
{
    public static async Task<PagedResult<T>> ReadAsync<TSource, T>(IQueryable<TSource> query,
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
