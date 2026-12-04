using System.ComponentModel.DataAnnotations;

namespace Activecampaign.Requests.ChildAccountSnapshots;

/// <summary>
/// The inputs of the DeleteChildAccountSnapshotsDeleteSnapshot operation.
/// </summary>
public sealed record DeleteChildAccountSnapshotsDeleteSnapshotRequest
{
    [RegularExpression("[1-9][0-9]{0,18}")]
    public required string SnapshotId { get; init; }
}
