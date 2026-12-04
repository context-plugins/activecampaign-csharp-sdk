namespace Activecampaign.Requests.Tags;

/// <summary>
/// The inputs of the RetrieveATag operation.
/// </summary>
public sealed record RetrieveATagRequest
{
    /// <summary>
    /// ID of the tag to retrieve
    /// </summary>
    public required int Id { get; init; }
}
