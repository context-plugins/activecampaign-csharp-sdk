namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the GetContactByEventId operation.
/// </summary>
public sealed record GetContactByEventIdRequest
{
    /// <summary>
    /// The Event's ID
    /// </summary>
    public required string EventId { get; init; }
}
