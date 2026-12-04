using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.Tasks;

/// <summary>
/// The inputs of the ListAllTaskOutcomes operation.
/// </summary>
public sealed record ListAllTaskOutcomesRequest
{
    /// <summary>
    /// 1 is for Negative, 2 is for Neutral and 3 is for Positive
    /// </summary>
    public FiltersSentiment? FiltersSentiment { get; init; }
}
