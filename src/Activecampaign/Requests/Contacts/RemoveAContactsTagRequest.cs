namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RemoveAContactsTag operation.
/// </summary>
public sealed record RemoveAContactsTagRequest
{
    /// <summary>
    /// The contactTag id
    /// </summary>
    public required int Id { get; init; }
}
