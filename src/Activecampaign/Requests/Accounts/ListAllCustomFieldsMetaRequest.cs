namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the ListAllCustomFieldsMeta operation.
/// </summary>
public sealed record ListAllCustomFieldsMetaRequest
{
    /// <summary>
    /// The number of fields returned per request.
    /// </summary>
    public int Limit { get; init; } = 100;
}
