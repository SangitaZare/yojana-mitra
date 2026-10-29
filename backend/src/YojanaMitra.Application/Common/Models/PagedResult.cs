namespace YojanaMitra.Application.Common.Models;

/// <summary>One page of a longer list, plus what the paginator needs.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
