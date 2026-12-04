namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the RetrieveACustomFieldContact operation.
/// </summary>
public sealed record RetrieveACustomFieldContactRequest
{
    /// <summary>
    /// ID of the field to retrieve
    /// </summary>
    public required int Id { get; init; }
}
