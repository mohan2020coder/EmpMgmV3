namespace EmployeeManagement.Web.ViewModels.Shared;

public sealed class PaginationViewModel
{
    public int PageNumber { get; init; }

    public int TotalPages { get; init; }

    public int TotalCount { get; init; }

    public int PageSize { get; init; }

    public string Action { get; init; } = "Index";

    public string Controller { get; init; } = string.Empty;

    public string PageParameter { get; init; } = "pageNumber";

    public IReadOnlyDictionary<string, string?> RouteValues { get; init; } =
        new Dictionary<string, string?>();

    public bool HasPrevious => PageNumber > 1;

    public bool HasNext => PageNumber < TotalPages;

    public int FirstItem => TotalCount == 0 ? 0 : ((PageNumber - 1) * PageSize) + 1;

    public int LastItem => TotalCount == 0 ? 0 : Math.Min(PageNumber * PageSize, TotalCount);
}
