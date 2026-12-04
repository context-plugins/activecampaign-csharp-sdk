using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models;

namespace Activecampaign.Requests.AiCustomizationDocuments;

/// <summary>
/// The inputs of the PatchAiCustomizationsDocumentsUpdate operation.
/// </summary>
public sealed record PatchAiCustomizationsDocumentsUpdateRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int ProfileId { get; init; }

    [Minimum(1)]
    [Maximum(2147483647)]
    public required int DocumentId { get; init; }

    public required UpdateDocumentRequest Body { get; init; }
}
