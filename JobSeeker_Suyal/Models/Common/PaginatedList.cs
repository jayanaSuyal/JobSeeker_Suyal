using Microsoft.EntityFrameworkCore;

namespace JobSeeker_Suyal.Models.Common;

/// <summary>Non-generic shape of a paged result, useful to views and partials.</summary>
public interface IPaginatedList
{
    int PageIndex { get; }
    int TotalPages { get; }
    int TotalCount { get; }
    int PageSize { get; }
    bool HasPreviousPage { get; }
    bool HasNextPage { get; }
}

/// <summary>
/// A page of results plus the information a Razor view needs to render paging links.
/// </summary>
public class PaginatedList<T> : List<T>, IPaginatedList
{
    public int PageIndex { get; private set; }
    public int TotalPages { get; private set; }
    public int TotalCount { get; private set; }
    public int PageSize { get; private set; }

    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;

    public PaginatedList(IEnumerable<T> items, int totalCount, int pageIndex, int pageSize)
    {
        TotalCount = totalCount;
        PageSize = pageSize;
        PageIndex = pageIndex;
        TotalPages = pageSize <= 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)pageSize);

        AddRange(items);
    }

    /// <summary>
    /// Pages an IQueryable. A page number below 1 or beyond the last page is clamped
    /// to a valid page instead of returning an empty screen.
    /// </summary>
    public static async Task<PaginatedList<T>> CreateAsync(
        IQueryable<T> source,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (pageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than zero.");
        }

        var count = await source.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(count / (double)pageSize);
        var currentPage = Math.Clamp(pageIndex, 1, Math.Max(totalPages, 1));

        var items = await source
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PaginatedList<T>(items, count, currentPage, pageSize);
    }
}
