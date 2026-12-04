using Activecampaign.Models;

namespace Activecampaign.Requests.Tasks;

/// <summary>
/// The inputs of the CreateATaskOutcome1 operation.
/// </summary>
public sealed record CreateATaskOutcome1Request
{
    public TasktypeOutcomeRelsRequest? Body { get; init; }
}
