namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactGoals operation.
/// </summary>
public sealed record RetrieveContactGoalsRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
