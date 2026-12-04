namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the ListAllAccounts operation.
/// </summary>
public sealed record ListAllAccountsRequest
{
    /// <summary>
    /// Search by name
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// Whether to compute the contactCount and dealCount counts for the number of contacts/deals associated with each account. Set it to true to include the right counts. If set to false or omitted from the call, then contactCount and dealCount will not be counted and be simply displayed as 0.
    /// </summary>
    public bool? CountDeals { get; init; }
}
