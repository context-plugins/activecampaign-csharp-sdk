using Activecampaign.Models;

namespace Activecampaign.Requests.Tasks;

/// <summary>
/// The inputs of the UpdateATaskOutcome operation.
/// </summary>
public sealed record UpdateATaskOutcomeRequest
{
    /// <summary>
    /// Task outcome's id
    /// </summary>
    public required int Id { get; init; }

    public TaskOutccomesRequest? Body { get; init; }
}
