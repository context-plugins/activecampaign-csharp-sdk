using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record UpdateCustomInstructionRequest
{
    [JsonPropertyName("custom_instruction")]
    [StringLength(65535, MinimumLength = 1)]
    public required string CustomInstruction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
