using Activecampaign.Models;

namespace Activecampaign.Requests.Ecommerce;

/// <summary>
/// The inputs of the CreateOrder operation.
/// </summary>
public sealed record CreateOrderRequest
{
    public EcomOrdersRequest? Body { get; init; }
}
