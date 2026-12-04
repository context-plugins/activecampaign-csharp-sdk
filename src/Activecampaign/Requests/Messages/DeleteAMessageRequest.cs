namespace Activecampaign.Requests.Messages;

/// <summary>
/// The inputs of the DeleteAMessage operation.
/// </summary>
public sealed record DeleteAMessageRequest
{
    /// <summary>
    /// ID of the message to delete
    /// </summary>
    public required string Id { get; init; }
}
