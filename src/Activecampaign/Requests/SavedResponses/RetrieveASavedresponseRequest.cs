namespace Activecampaign.Requests.SavedResponses;

/// <summary>
/// The inputs of the RetrieveASavedresponse operation.
/// </summary>
public sealed record RetrieveASavedresponseRequest
{
    /// <summary>
    /// ID of the saved response to remove
    /// </summary>
    public required int Id { get; init; }
}
