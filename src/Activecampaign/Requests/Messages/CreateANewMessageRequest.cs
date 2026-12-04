using Activecampaign.Models;

namespace Activecampaign.Requests.Messages;

/// <summary>
/// The inputs of the CreateANewMessage operation.
/// </summary>
public sealed record CreateANewMessageRequest
{
    public MessagesRequest? Body { get; init; }
}
