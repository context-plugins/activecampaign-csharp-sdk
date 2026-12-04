namespace Activecampaign.Requests.EventTrackingApi;

/// <summary>
/// The inputs of the RemoveEventNameOnly operation.
/// </summary>
public sealed record RemoveEventNameOnlyRequest
{
    /// <summary>
    /// Name of event to delete. Spaces in names are allowed, but must be encoded (for example, "my%20event").
    /// </summary>
    public required string EventName { get; init; }
}
