namespace Activecampaign.Requests.SavedResponses;

/// <summary>
/// The inputs of the GetASavedresponse operation.
/// </summary>
public sealed record GetASavedresponseRequest
{
    /// <summary>
    /// ID of the saved Response to recieve
    /// </summary>
    public required int Id { get; init; }
}
