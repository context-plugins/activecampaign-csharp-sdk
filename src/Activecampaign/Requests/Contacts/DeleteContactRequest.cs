namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the DeleteContact operation.
/// </summary>
public sealed record DeleteContactRequest
{
    /// <summary>
    /// The contact id
    /// </summary>
    public required int Id { get; init; }
}
