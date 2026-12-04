namespace Activecampaign.Requests.Personalizations;

/// <summary>
/// The inputs of the BulkDeleteVariables operation.
/// </summary>
public sealed record BulkDeleteVariablesRequest
{
    /// <summary>
    /// List of variables to be deleted, ie: 1,2,3
    /// </summary>
    public string? Ids { get; init; }
}
