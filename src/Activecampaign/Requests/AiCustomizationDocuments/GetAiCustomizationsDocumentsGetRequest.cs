using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Requests.AiCustomizationDocuments;

/// <summary>
/// The inputs of the GetAiCustomizationsDocumentsGet operation.
/// </summary>
public sealed record GetAiCustomizationsDocumentsGetRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int ProfileId { get; init; }

    [Minimum(1)]
    [Maximum(2147483647)]
    public required int DocumentId { get; init; }
}
