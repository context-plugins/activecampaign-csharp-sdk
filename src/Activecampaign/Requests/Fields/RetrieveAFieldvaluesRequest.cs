namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the RetrieveAFieldvalues operation.
/// </summary>
public sealed record RetrieveAFieldvaluesRequest
{
    /// <summary>
    /// ID of the fieldValue to retrieve
    /// </summary>
    public required string Id { get; init; }
}
