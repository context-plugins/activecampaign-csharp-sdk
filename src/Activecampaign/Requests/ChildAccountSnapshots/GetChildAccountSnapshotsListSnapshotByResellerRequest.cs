using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Requests.ChildAccountSnapshots;

/// <summary>
/// The inputs of the GetChildAccountSnapshotsListSnapshotByReseller operation.
/// </summary>
public sealed record GetChildAccountSnapshotsListSnapshotByResellerRequest
{
    /// <summary>
    /// Pagination cursor token for the next page of results. Use the value from the previous response's next_cursor.
    /// </summary>
    public string NextCursor { get; init; } = "";

    /// <summary>
    /// Number of snapshots per page.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 25;

    /// <summary>
    /// Filter snapshots by name.
    /// </summary>
    public string? Name { get; init; }
}
