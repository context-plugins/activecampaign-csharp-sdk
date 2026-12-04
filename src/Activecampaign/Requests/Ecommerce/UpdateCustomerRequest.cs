using Activecampaign.Models;

namespace Activecampaign.Requests.Ecommerce;

/// <summary>
/// The inputs of the UpdateCustomer operation.
/// </summary>
public sealed record UpdateCustomerRequest
{
    /// <summary>
    /// The id of the customer to update
    /// </summary>
    public required string Id { get; init; }

    public EcomCustomersRequestUpdateCustomer? Body { get; init; }
}
