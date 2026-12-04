using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record CreateCustomInstructionRequest
{
    /// <summary>
    /// Custom instruction to be used for AI responses. It is validated to ensure it is safe for AI use.
    /// </summary>
    [JsonPropertyName("custom_instruction")]
    [StringLength(65535, MinimumLength = 1)]
    public required string CustomInstruction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_enabled")]
    public bool? IsEnabled { get; init; }
}
