namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the DeleteACustomFieldValue operation.
/// </summary>
public sealed record DeleteACustomFieldValueRequest
{
    /// <summary>
    /// ID of the dealCustomFieldData to retrieve
    /// </summary>
    public required int Id { get; init; }
}
