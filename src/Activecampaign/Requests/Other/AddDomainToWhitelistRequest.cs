using Activecampaign.Models;

namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the AddDomainToWhitelist operation.
/// </summary>
public sealed record AddDomainToWhitelistRequest
{
    public PrismUrlWhitelistingsRequest? Body { get; init; }
}
