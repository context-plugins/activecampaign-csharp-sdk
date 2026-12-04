namespace Activecampaign.Requests.Ecommerce;

/// <summary>
/// The inputs of the GetCustomer operation.
/// </summary>
public sealed record GetCustomerRequest
{
    /// <summary>
    /// The id of the customer to retrieve
    /// </summary>
    public required string Id { get; init; }
}
