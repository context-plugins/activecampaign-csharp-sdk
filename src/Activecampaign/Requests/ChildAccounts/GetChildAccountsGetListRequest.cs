using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.ChildAccounts;

/// <summary>
/// The inputs of the GetChildAccountsGetList operation.
/// </summary>
public sealed record GetChildAccountsGetListRequest
{
    public string? Search { get; init; }

    [Minimum(1)]
    [Maximum(2147483647)]
    public int? Id { get; init; }

    [Minimum(1)]
    public int Page { get; init; } = 1;

    [Minimum(1)]
    [Maximum(1000)]
    public int Limit { get; init; } = 20;

    public bool? IsArchived { get; init; }

    public SortBy SortBy { get; init; } = SortBy.UpdatedAt;

    public SortDirection SortDirection { get; init; } = SortDirection.Desc;
}
