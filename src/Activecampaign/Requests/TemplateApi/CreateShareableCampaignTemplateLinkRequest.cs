namespace Activecampaign.Requests.TemplateApi;

/// <summary>
/// The inputs of the CreateShareableCampaignTemplateLink operation.
/// </summary>
public sealed record CreateShareableCampaignTemplateLinkRequest
{
    /// <summary>
    /// ActiveCampaign Account API Key
    /// </summary>
    public string? ApiKey { get; init; }

    /// <summary>
    /// The id of the campaign template to be shared
    /// </summary>
    public int? Id { get; init; }
}
