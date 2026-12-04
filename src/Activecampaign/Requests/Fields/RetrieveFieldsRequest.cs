namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the RetrieveFields operation.
/// </summary>
public sealed record RetrieveFieldsRequest
{
    /// <summary>
    /// The number of fields returned per request.
    /// </summary>
    public int Limit { get; init; } = 100;

    /// <summary>
    /// The custom field's persistant tag to filter by (Ex: CUSTOMER_GROUP)
    /// </summary>
    public string? FiltersPerstag { get; init; }
}
