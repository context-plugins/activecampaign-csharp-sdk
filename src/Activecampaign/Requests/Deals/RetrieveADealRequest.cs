namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the RetrieveADeal operation.
/// </summary>
public sealed record RetrieveADealRequest
{
    /// <summary>
    /// The Deal's id
    /// </summary>
    public required int Id { get; init; }
}
