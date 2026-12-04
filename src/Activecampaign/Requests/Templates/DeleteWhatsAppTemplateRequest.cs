using System;

namespace Activecampaign.Requests.Templates;

/// <summary>
/// The inputs of the DeleteWhatsAppTemplate operation.
/// </summary>
public sealed record DeleteWhatsAppTemplateRequest
{
    public required Guid Id { get; init; }
}
