namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the DeleteASecondaryContact operation.
/// </summary>
public sealed record DeleteASecondaryContactRequest
{
    /// <summary>
    /// Secondary Contact's id
    /// </summary>
    public required int Id { get; init; }
}
