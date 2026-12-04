using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the UpdateADealNew operation.
/// </summary>
public sealed record UpdateADealNewRequest
{
    /// <summary>
    /// The Deal's id
    /// </summary>
    public required int Id { get; init; }

    public DealsRequestUpdateADealNew? Body { get; init; }
}
