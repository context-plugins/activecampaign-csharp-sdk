namespace Activecampaign.Requests.Lists;

/// <summary>
/// The inputs of the RetrieveAllLists operation.
/// </summary>
public sealed record RetrieveAllListsRequest
{
    /// <summary>
    /// Filter by the name of the list
    /// </summary>
    public string? FiltersName { get; init; }

    /// <summary>
    /// Limit the number of returned results
    /// </summary>
    public int? Limit { get; init; }

    /// <summary>
    /// Filters lists by list name according to the operator specified. (See supported operators below)
    /// </summary>
    public string? FiltersNameOperator { get; init; }

    /// <summary>
    /// Orders filtered results by weight, ascending order, or descending order. If weight is used, exact matches are returned first, followed by matches starting with what was filtered by, followed by the rest of the results.
    /// </summary>
    public string? OrdersName { get; init; }
}
