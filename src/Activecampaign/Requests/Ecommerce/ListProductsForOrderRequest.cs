namespace Activecampaign.Requests.Ecommerce;

/// <summary>
/// The inputs of the ListProductsForOrder operation.
/// </summary>
public sealed record ListProductsForOrderRequest
{
    /// <summary>
    /// The ID of the order whose products you'd like returned.
    /// </summary>
    public required string Id { get; init; }
}
