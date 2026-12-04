using Activecampaign.Models;

namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the UpdateASecondaryContact operation.
/// </summary>
public sealed record UpdateASecondaryContactRequest
{
    /// <summary>
    /// Secondary Contact's id
    /// </summary>
    public required int Id { get; init; }

    public ContactDealsRequestUpdateASecondaryContact? Body { get; init; }
}
