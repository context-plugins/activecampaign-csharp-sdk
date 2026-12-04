using Activecampaign.Models;

namespace Activecampaign.Requests.Ecommerce;

/// <summary>
/// The inputs of the CreateCustomer operation.
/// </summary>
public sealed record CreateCustomerRequest
{
    public EcomCustomersRequest? Body { get; init; }
}
