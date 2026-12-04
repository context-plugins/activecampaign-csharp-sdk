namespace Activecampaign.Requests.Ecommerce;

/// <summary>
/// The inputs of the DeleteCustomer operation.
/// </summary>
public sealed record DeleteCustomerRequest
{
    /// <summary>
    /// The id of the customer to delete.
    /// </summary>
    public required string Id { get; init; }
}
