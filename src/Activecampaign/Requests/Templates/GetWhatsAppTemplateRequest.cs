using System;

namespace Activecampaign.Requests.Templates;

/// <summary>
/// The inputs of the GetWhatsAppTemplate operation.
/// </summary>
public sealed record GetWhatsAppTemplateRequest
{
    public required Guid Id { get; init; }
}
