namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the DeleteADeal operation.
/// </summary>
public sealed record DeleteADealRequest
{
    /// <summary>
    /// The Deal's id
    /// </summary>
    public required int Id { get; init; }
}
