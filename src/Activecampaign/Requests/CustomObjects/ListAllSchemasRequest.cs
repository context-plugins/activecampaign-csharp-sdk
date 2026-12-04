using System.Collections.Generic;

namespace Activecampaign.Requests.CustomObjects;

/// <summary>
/// The inputs of the ListAllSchemas operation.
/// </summary>
public sealed record ListAllSchemasRequest
{
    /// <summary>
    /// The number of schemas to retrieve for each API call. Maximum value is 100.
    /// </summary>
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Offset index of items to return
    /// </summary>
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Array of sorting criteria to fetch items
    /// </summary>
    public IReadOnlyList<string>? Orders { get; init; }

    /// <summary>
    /// Filters schemas by different criteria
    /// </summary>
    public string? Filters { get; init; }

    /// <summary>
    /// Toggle which fields are shown in the response body of a schema (if there hidden due to e.g. recently being deleted). Omit this parameter entirely to hide fields by default.
    /// </summary>
    public string ShowFields { get; init; } = "all";
}
