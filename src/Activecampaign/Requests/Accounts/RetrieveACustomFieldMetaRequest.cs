namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the RetrieveACustomFieldMeta operation.
/// </summary>
public sealed record RetrieveACustomFieldMetaRequest
{
    /// <summary>
    /// ID of the field to retrieve
    /// </summary>
    public required int Id { get; init; }
}
