using Activecampaign.Models;

namespace Activecampaign.Requests.Tasks;

/// <summary>
/// The inputs of the UpdateATaskOutcome1 operation.
/// </summary>
public sealed record UpdateATaskOutcome1Request
{
    /// <summary>
    /// Task type - outcome relation's id
    /// </summary>
    public required int Id { get; init; }

    public TasktypeOutcomeRelsRequestUpdateATaskOutcome1? Body { get; init; }
}
