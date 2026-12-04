namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the BulkDeleteAccounts operation.
/// </summary>
public sealed record BulkDeleteAccountsRequest
{
    /// <summary>
    /// An integer id of the account to be deleted
    /// </summary>
    public int? Ids { get; init; }
}
