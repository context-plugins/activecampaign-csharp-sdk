using System.Collections.Generic;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.Lists;

/// <summary>
/// The inputs of the ExclusionsRetrieveAList operation.
/// </summary>
public sealed record ExclusionsRetrieveAListRequest
{
    /// <summary>
    /// Filters by the match phrase, for example <c>filters[matchPhrase]=.com</c>
    /// </summary>
    public string? FiltersMatchPhrase { get; init; }

    /// <summary>
    /// Filters by the list ID, for example <c>filters[lists][]=1</c>. You can filter by many list IDs
    /// </summary>
    public IReadOnlyList<int>? FiltersLists { get; init; }

    /// <summary>
    /// Sort by the matchPhrase
    /// </summary>
    public OrdersMatchPhrase? OrdersMatchPhrase { get; init; }

    /// <summary>
    /// Sort by lists IDs
    /// </summary>
    public OrdersLists? OrdersLists { get; init; }
}
