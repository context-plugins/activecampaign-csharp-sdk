using Activecampaign.Models;

namespace Activecampaign.Requests.ChildAccountSnapshots;

/// <summary>
/// The inputs of the PostChildAccountSnapshotsCreateSnapshot operation.
/// </summary>
public sealed record PostChildAccountSnapshotsCreateSnapshotRequest
{
    public required Am2CreateSnapshotRequest Body { get; init; }
}
