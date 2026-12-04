namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the DeleteACustomField operation.
/// </summary>
public sealed record DeleteACustomFieldRequest
{
    /// <summary>
    /// ID of the field to delete
    /// </summary>
    public required int Id { get; init; }
}
