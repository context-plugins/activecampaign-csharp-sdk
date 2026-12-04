namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the ListAllEmailActivities operation.
/// </summary>
public sealed record ListAllEmailActivitiesRequest
{
    /// <summary>
    /// Set this parameter to return only email activities belonging to a given subscriber.
    /// </summary>
    public int? FiltersSubscriberid { get; init; }

    /// <summary>
    /// Set this parameter to return only email activities belonging to a given deal.
    /// </summary>
    public int? FiltersDealId { get; init; }
}
