using System;
using System.Text.Json.Serialization;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Models;

public record ChildAccountListResponse
{
    [JsonPropertyName("hosted_accounts")]
    public required HostedAccounts HostedAccounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("pagination")]
    public required ChildAccountsPaginationMetadata Pagination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
