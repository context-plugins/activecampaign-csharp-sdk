using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Requests.AiCustomizationDocuments;

/// <summary>
/// The inputs of the DeleteAiCustomizationsDocumentsDelete operation.
/// </summary>
public sealed record DeleteAiCustomizationsDocumentsDeleteRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int ProfileId { get; init; }

    [Minimum(1)]
    [Maximum(2147483647)]
    public required int DocumentId { get; init; }
}
