namespace Activecampaign.Requests.Messages;

/// <summary>
/// The inputs of the RetrieveAMessage operation.
/// </summary>
public sealed record RetrieveAMessageRequest
{
    /// <summary>
    /// ID of the message to retrieve
    /// </summary>
    public required string Id { get; init; }
}
