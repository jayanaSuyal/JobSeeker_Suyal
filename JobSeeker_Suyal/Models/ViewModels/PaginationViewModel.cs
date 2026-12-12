using JobSeeker_Suyal.Models.Common;

namespace JobSeeker_Suyal.Models.ViewModels;

/// <summary>Everything the shared pager partial needs, including filter values to keep in the URL.</summary>
public class PaginationViewModel
{
    public int PageIndex { get; private init; }
    public int TotalPages { get; private init; }
    public int TotalCount { get; private init; }
    public string Action { get; private init; } = "Index";
    public string Controller { get; private init; } = "Home";
    public Dictionary<string, string?> RouteValues { get; private init; } = new();
    public IReadOnlyList<int?> Pages { get; private init; } = Array.Empty<int?>();

    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;

    public static PaginationViewModel From(
        IPaginatedList source,
        string action,
        string controller,
        IDictionary<string, string?>? routeValues = null)
    {
        var values = routeValues is null
            ? new Dictionary<string, string?>()
            : new Dictionary<string, string?>(routeValues);

        return new PaginationViewModel
        {
            PageIndex = source.PageIndex,
            TotalPages = source.TotalPages,
            TotalCount = source.TotalCount,
            Action = action,
            Controller = controller,
            RouteValues = values,
            Pages = BuildPages(source.PageIndex, source.TotalPages)
        };
    }

    private static IReadOnlyList<int?> BuildPages(int current, int total)
    {
        if (total <= 0)
        {
            return Array.Empty<int?>();
        }

        if (total <= 7)
        {
            return Enumerable.Range(1, total).Cast<int?>().ToList();
        }

        var pages = new List<int?> { 1 };

        if (current > 3)
        {
            pages.Add(null);
        }

        var start = Math.Max(2, current - 1);
        var end = Math.Min(total - 1, current + 1);

        for (var page = start; page <= end; page++)
        {
            pages.Add(page);
        }

        if (current < total - 2)
        {
            pages.Add(null);
        }

        pages.Add(total);
        return pages;
    }
}
