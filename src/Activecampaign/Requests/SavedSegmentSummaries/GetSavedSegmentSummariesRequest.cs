using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.SavedSegmentSummaries;

/// <summary>
/// The inputs of the GetSavedSegmentSummaries operation.
/// </summary>
public sealed record GetSavedSegmentSummariesRequest
{
    /// <summary>
    /// Page Number
    /// </summary>
    [Minimum(1)]
    public int? Page { get; init; }

    /// <summary>
    /// Page Size
    /// </summary>
    [Minimum(1)]
    [Maximum(10000)]
    public int PageSize { get; init; } = 20;

    /// <summary>
    /// Single sort value. Dash sign indicates descending order
    /// </summary>
    public SortSegmentsSavedSegmentSummariesApi Sort { get; init; } = SortSegmentsSavedSegmentSummariesApi.UpdatedDate2;

    /// <summary>
    /// Search for Saved Segments by name. Not case sensitive
    /// </summary>
    public string? Search { get; init; }
}
