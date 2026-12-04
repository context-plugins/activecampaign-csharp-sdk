using Activecampaign.Models;

namespace Activecampaign.Requests.Messages;

/// <summary>
/// The inputs of the UpdateAMessage operation.
/// </summary>
public sealed record UpdateAMessageRequest
{
    /// <summary>
    /// ID of the message to update
    /// </summary>
    public required string Id { get; init; }

    public MessagesRequestUpdateAMessage? Body { get; init; }
}
