namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the ListAllCustomFieldValues2 operation.
/// </summary>
public sealed record ListAllCustomFieldValues2Request
{
    /// <summary>
    /// Filter results by a specific account (note that Id uses a capital I)
    /// </summary>
    public string? FiltersCustomerAccountId { get; init; }
}
