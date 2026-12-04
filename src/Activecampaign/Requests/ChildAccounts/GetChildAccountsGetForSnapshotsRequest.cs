using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.ChildAccounts;

/// <summary>
/// The inputs of the GetChildAccountsGetForSnapshots operation.
/// </summary>
public sealed record GetChildAccountsGetForSnapshotsRequest
{
    /// <summary>
    /// Field to sort by (e.g. date_time)
    /// </summary>
    public string? SortBy { get; init; }

    /// <summary>
    /// Sort direction: asc or desc
    /// </summary>
    public SortDirection? SortDirection { get; init; }

    /// <summary>
    /// Filter accounts by name
    /// </summary>
    public string? Search { get; init; }
}
