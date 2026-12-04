namespace Activecampaign.Requests.Lists;

/// <summary>
/// The inputs of the RetrieveAList operation.
/// </summary>
public sealed record RetrieveAListRequest
{
    /// <summary>
    /// ID of the lists to retrieve
    /// </summary>
    public required string Id { get; init; }
}
