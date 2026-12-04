using Activecampaign.Models;

namespace Activecampaign.Requests.BrandingApi;

/// <summary>
/// The inputs of the UpdateBranding operation.
/// </summary>
public sealed record UpdateBrandingRequest
{
    /// <summary>
    /// Branding ID
    /// </summary>
    public int Id { get; init; } = 1;

    public BrandingsRequest? Body { get; init; }
}
