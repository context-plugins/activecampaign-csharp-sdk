namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the RemoveDomainFromWhitelist operation.
/// </summary>
public sealed record RemoveDomainFromWhitelistRequest
{
    /// <summary>
    /// The id of the whitelisted domain. Can be retrieved using the GET /prism/urlWhitelistings endpoint
    /// </summary>
    public string DomainId { get; init; } = "";
}
