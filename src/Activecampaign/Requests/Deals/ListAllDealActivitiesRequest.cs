namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the ListAllDealActivities operation.
/// </summary>
public sealed record ListAllDealActivitiesRequest
{
    /// <summary>
    /// Include this param to exclude "email", "connection_email", and "LinkData" activity types
    /// </summary>
    public string? Exclude { get; init; }

    /// <summary>
    /// Filter by deal ID
    /// </summary>
    public string? Deal { get; init; }

    /// <summary>
    /// Enter any dataType (see Response Details) to filter by that type. Examples: "userid" or task" or "note"
    /// </summary>
    public string? FiltersDataType { get; init; }

    /// <summary>
    /// Enter any dataId (see Response details) to filter by related object. Example "291" for a note with ID 291
    /// </summary>
    public string? FiltersDataId { get; init; }
}
