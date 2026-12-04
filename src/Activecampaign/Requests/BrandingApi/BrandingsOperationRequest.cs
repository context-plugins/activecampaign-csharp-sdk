namespace Activecampaign.Requests.BrandingApi;

/// <summary>
/// The inputs of the Brandings operation.
/// </summary>
public sealed record BrandingsOperationRequest
{
    /// <summary>
    /// ActiveCampaign API key
    /// </summary>
    public string? ApiKey { get; init; }
}
