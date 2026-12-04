using System;

namespace Activecampaign.Requests.Ecommerce;

/// <summary>
/// The inputs of the ListAllOrders operation.
/// </summary>
public sealed record ListAllOrdersRequest
{
    /// <summary>
    /// Filter by the connection id. Must be greater than 0.
    /// </summary>
    public int? FiltersConnectionid { get; init; }

    /// <summary>
    /// Filter by the external id of the order.
    /// </summary>
    public int? FiltersExternalid { get; init; }

    /// <summary>
    /// Filter by the external checkout id
    /// </summary>
    public string? FiltersExternalcheckoutid { get; init; }

    /// <summary>
    /// Filter by the customer email address.
    /// </summary>
    public string? FiltersEmail { get; init; }

    /// <summary>
    /// Filter by the state of the order. 0 = Pending, 1 = Completed, 2 = Abandoned, 3 = Recovered, 4 = Waiting (Customer checked out but payment is not yet completed)
    /// </summary>
    public int? FiltersState { get; init; }

    /// <summary>
    /// Filter by the customer id
    /// </summary>
    public string? FiltersCustomerid { get; init; }

    /// <summary>
    /// Filter by the external created date
    /// </summary>
    public DateTimeOffset? FiltersExternalCreatedDate { get; init; }

    /// <summary>
    /// Order by connection ID. Accepted values are ASC or DESC.
    /// </summary>
    public int? OrdersConnectionid { get; init; }

    /// <summary>
    /// Order by external ID. Accepted values are ASC or DESC.
    /// </summary>
    public int? OrdersExternalid { get; init; }

    /// <summary>
    /// Order by external checkout ID. Accepted values are ASC or DESC.
    /// </summary>
    public string? OrdersExternalcheckoutid { get; init; }

    /// <summary>
    /// Order by email. Accepted values are ASC or DESC.
    /// </summary>
    public string? OrdersEmail { get; init; }

    /// <summary>
    /// Order by state. Accepted values are ASC or DESC.
    /// </summary>
    public int? OrdersState { get; init; }

    /// <summary>
    /// Order by customer ID. Accepted values are ASC or DESC.
    /// </summary>
    public string? OrdersCustomerid { get; init; }

    /// <summary>
    /// Order by external created date. Accepted values are ASC or DESC.
    /// </summary>
    public DateTimeOffset? OrdersExternalCreatedDate { get; init; }
}
