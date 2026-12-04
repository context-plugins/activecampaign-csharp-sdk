namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the RetrieveACustomFieldValue operation.
/// </summary>
public sealed record RetrieveACustomFieldValueRequest
{
    /// <summary>
    /// ID of the dealCustomFieldData to retrieve
    /// </summary>
    public required int Id { get; init; }
}
