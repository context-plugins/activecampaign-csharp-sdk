namespace Activecampaign.Requests.Tags;

/// <summary>
/// The inputs of the DeleteATag operation.
/// </summary>
public sealed record DeleteATagRequest
{
    /// <summary>
    /// ID of the tag to remove
    /// </summary>
    public required int Id { get; init; }
}
