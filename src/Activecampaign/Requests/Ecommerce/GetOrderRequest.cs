namespace Activecampaign.Requests.Ecommerce;

/// <summary>
/// The inputs of the GetOrder operation.
/// </summary>
public sealed record GetOrderRequest
{
    /// <summary>
    /// The id of the order to retrieve.
    /// </summary>
    public required int EcomOrderId { get; init; }
}
