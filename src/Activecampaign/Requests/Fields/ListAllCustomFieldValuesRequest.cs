namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the ListAllCustomFieldValues operation.
/// </summary>
public sealed record ListAllCustomFieldValuesRequest
{
    /// <summary>
    /// ID of the field the value belongs to.
    /// </summary>
    public string? FiltersFieldid { get; init; }

    /// <summary>
    /// Value of the custom field for a specific contact
    /// </summary>
    public string? FiltersVal { get; init; }
}
