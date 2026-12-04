namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the ListAllAssociations1 operation.
/// </summary>
public sealed record ListAllAssociations1Request
{
    /// <summary>
    /// Filter by Contact ID
    /// </summary>
    public int? FiltersContact { get; init; }

    /// <summary>
    /// Filter by Account ID
    /// </summary>
    public int? FiltersAccount { get; init; }
}
