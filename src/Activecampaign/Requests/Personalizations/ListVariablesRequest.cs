namespace Activecampaign.Requests.Personalizations;

/// <summary>
/// The inputs of the ListVariables operation.
/// </summary>
public sealed record ListVariablesRequest
{
    /// <summary>
    /// Order variables by format (ASC/DESC)
    /// </summary>
    public string? OrdersFormat { get; init; }

    /// <summary>
    /// Order variables by tag (ASC/DESC)
    /// </summary>
    public string? OrdersTag { get; init; }

    /// <summary>
    /// Order variables by name (ASC/DESC)
    /// </summary>
    public string? OrdersName { get; init; }

    /// <summary>
    /// Order variables by content (ASC/DESC)
    /// </summary>
    public string? OrdersContent { get; init; }

    /// <summary>
    /// Filter by variable name
    /// </summary>
    public string? FilterName { get; init; }

    /// <summary>
    /// Filter by variable tag
    /// </summary>
    public string? FilterTag { get; init; }

    /// <summary>
    /// Filter by name of list
    /// </summary>
    public string? FilterListName { get; init; }

    /// <summary>
    /// Contents of variable
    /// </summary>
    public string? FilterContent { get; init; }

    /// <summary>
    /// Filter by tag format (html, text)
    /// </summary>
    public string? FilterFormat { get; init; }

    /// <summary>
    /// Result limit (Default: 20)
    /// </summary>
    public int Limit { get; init; } = 20;
}
