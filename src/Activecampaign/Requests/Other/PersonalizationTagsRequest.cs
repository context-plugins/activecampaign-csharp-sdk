namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the PersonalizationTags operation.
/// </summary>
public sealed record PersonalizationTagsRequest
{
    /// <summary>
    /// (optional) Comma separated values: contacts,accounts,deals,customobjects,message,messageVariables,social,surveymonkey,dropbox,ecom
    /// </summary>
    public string? Scope { get; init; }

    /// <summary>
    /// (optional)
    /// </summary>
    public int? CampaignId { get; init; }
}
