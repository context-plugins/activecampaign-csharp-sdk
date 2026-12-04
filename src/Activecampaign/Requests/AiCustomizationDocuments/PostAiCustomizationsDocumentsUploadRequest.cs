using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.AiCustomizationDocuments;

/// <summary>
/// The inputs of the PostAiCustomizationsDocumentsUpload operation.
/// </summary>
public sealed record PostAiCustomizationsDocumentsUploadRequest
{
    [RegularExpression("[1-9][0-9]{0,18}")]
    public required string ProfileId { get; init; }

    public required BinaryContent File { get; init; }

    [MaxLength(2000)]
    public string? Description { get; init; }

    public IReadOnlyList<Tag>? Tags { get; init; }
}
