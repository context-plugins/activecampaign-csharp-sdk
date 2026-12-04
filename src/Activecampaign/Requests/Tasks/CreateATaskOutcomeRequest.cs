using Activecampaign.Models;

namespace Activecampaign.Requests.Tasks;

/// <summary>
/// The inputs of the CreateATaskOutcome operation.
/// </summary>
public sealed record CreateATaskOutcomeRequest
{
    public TaskOutcomesRequest? Body { get; init; }
}
