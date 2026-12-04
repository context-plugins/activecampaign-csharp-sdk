namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the ListAllCustomFielddataFieldValues operation.
/// </summary>
public sealed record ListAllCustomFielddataFieldValuesRequest
{
    /// <summary>
    /// Filter results by a specific deal (note that Id uses a capital I)
    /// </summary>
    public string? FiltersDealId { get; init; }
}
