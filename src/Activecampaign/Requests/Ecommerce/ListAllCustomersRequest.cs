namespace Activecampaign.Requests.Ecommerce;

/// <summary>
/// The inputs of the ListAllCustomers operation.
/// </summary>
public sealed record ListAllCustomersRequest
{
    /// <summary>
    /// Filter by the email address of a customer.
    /// </summary>
    public string? FiltersEmail { get; init; }

    /// <summary>
    /// Filter by the id of the customer in the external service.
    /// </summary>
    public string? FiltersExternalid { get; init; }

    /// <summary>
    /// Filter by the id of the connection object for the service where the customer originates.
    /// </summary>
    public string? FiltersConnectionid { get; init; }
}
