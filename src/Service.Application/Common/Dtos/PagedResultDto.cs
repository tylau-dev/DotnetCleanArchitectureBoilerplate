namespace Service.Application.Common.Dtos;

/// <summary>
/// Wraps a paginated result set with metadata for the caller.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed record PagedResultDto<T>
{
    /// <summary>Gets the items on the current page.</summary>
    public required IReadOnlyCollection<T> Items { get; init; }

    /// <summary>Gets the total number of items across all pages.</summary>
    public required int TotalCount { get; init; }

    /// <summary>Gets the 1-based current page number.</summary>
    public required int Page { get; init; }

    /// <summary>Gets the maximum number of items per page.</summary>
    public required int PageSize { get; init; }
}
