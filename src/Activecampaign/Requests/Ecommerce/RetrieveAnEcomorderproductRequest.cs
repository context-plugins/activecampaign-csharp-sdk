namespace Activecampaign.Requests.Ecommerce;

/// <summary>
/// The inputs of the RetrieveAnEcomorderproduct operation.
/// </summary>
public sealed record RetrieveAnEcomorderproductRequest
{
    /// <summary>
    /// The ID of the product you'd like returned.
    /// </summary>
    public required string Id { get; init; }
}
