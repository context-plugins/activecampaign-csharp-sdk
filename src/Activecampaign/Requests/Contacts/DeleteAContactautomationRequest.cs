namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the DeleteAContactautomation operation.
/// </summary>
public sealed record DeleteAContactautomationRequest
{
    /// <summary>
    /// ID of the contactAutomation to delete
    /// </summary>
    public required int Id { get; init; }
}
