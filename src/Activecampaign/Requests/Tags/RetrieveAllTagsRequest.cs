using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.Tags;

/// <summary>
/// The inputs of the RetrieveAllTags operation.
/// </summary>
public sealed record RetrieveAllTagsRequest
{
    /// <summary>
    /// Filter by name of tag(s); "contains" operator is assumed.
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// Filters tags by tag name according to the operator specified. Operators currently supported: <c>eq</c>, <c>neq</c>, <c>lt</c>, <c>lte</c>, <c>gt</c>, <c>gte</c>, <c>contains</c>, <c>starts_with</c>
    /// </summary>
    public string? FiltersSearchOperator { get; init; }

    /// <summary>
    /// Orders filtered results by weight, ascending order, or descending order. If <c>weight</c> is used, exact matches are returned first, followed by matches starting with what was filtered by, followed by the rest of the results.
    /// </summary>
    public OrdersSearch? OrdersSearch { get; init; }
}
