using Activecampaign.Models;

namespace Activecampaign.Requests.Ecommerce;

/// <summary>
/// The inputs of the UpdateOrder operation.
/// </summary>
public sealed record UpdateOrderRequest
{
    /// <summary>
    /// The ID of the order to update
    /// </summary>
    public required string Id { get; init; }

    public EcomOrdersRequestUpdateOrder? Body { get; init; }
}
