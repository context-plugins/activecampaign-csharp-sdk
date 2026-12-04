namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactNotes operation.
/// </summary>
public sealed record RetrieveContactNotesRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
