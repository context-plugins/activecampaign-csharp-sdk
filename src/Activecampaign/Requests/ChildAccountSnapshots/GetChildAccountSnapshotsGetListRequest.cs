using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Requests.ChildAccountSnapshots;

/// <summary>
/// The inputs of the GetChildAccountSnapshotsGetList operation.
/// </summary>
public sealed record GetChildAccountSnapshotsGetListRequest
{
    /// <summary>
    /// Filter by status. Supports multiple comma-separated values (e.g., in_progress,success)
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// Page number
    /// </summary>
    [Minimum(1)]
    [Maximum(1000000000)]
    public int Page { get; init; } = 1;

    /// <summary>
    /// Items per page
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public int PerPage { get; init; } = 20;
}
