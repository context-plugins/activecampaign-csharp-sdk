using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Requests.AiCustomizationDocuments;

/// <summary>
/// The inputs of the GetAiCustomizationsDocumentsList operation.
/// </summary>
public sealed record GetAiCustomizationsDocumentsListRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int ProfileId { get; init; }

    [Minimum(1)]
    public int Page { get; init; } = 1;

    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;
}
