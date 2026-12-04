namespace Activecampaign.Requests.BrandingApi;

/// <summary>
/// The inputs of the GetBranding operation.
/// </summary>
public sealed record GetBrandingRequest
{
    public required int Id { get; init; }
}
