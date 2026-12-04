namespace Activecampaign.Requests.Ecommerce;

/// <summary>
/// The inputs of the DeleteOrder operation.
/// </summary>
public sealed record DeleteOrderRequest
{
    /// <summary>
    /// The id of the order to delete.
    /// </summary>
    public required int EcomOrderId { get; init; }
}
