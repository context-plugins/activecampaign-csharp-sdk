namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveAContactautomation operation.
/// </summary>
public sealed record RetrieveAContactautomationRequest
{
    /// <summary>
    /// ID of the contactAutomation to retrieve
    /// </summary>
    public required int Id { get; init; }
}
