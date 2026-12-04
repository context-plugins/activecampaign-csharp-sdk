using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Validation;
using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Models;

public record ContactReadSimple
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("first_name")]
    [MaxLength(100)]
    public string? FirstName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_name")]
    [MaxLength(100)]
    public string? LastName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [MaxLength(254)]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public JsonElement? Meta { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canonical_phone")]
    [MaxLength(30)]
    public string? CanonicalPhone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_deleted")]
    public bool? IsDeleted { get; init; }

    [JsonPropertyName("phone")]
    public required string Phone
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_on")]
    public DateTimeOffset? CreatedOn { get; init; }

    [JsonPropertyName("last_updated_on")]
    public required DateTimeOffset LastUpdatedOn { get; init; }

    [JsonPropertyName("source")]
    [MaxLength(255)]
    public required string Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("external_url")]
    [MaxLength(200)]
    [Format(FormatKind.Uri)]
    public string? ExternalUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactReadSimple? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Email.ValueEquals(other.Email)
            && Meta.ValueEquals(other.Meta)
            && CanonicalPhone.ValueEquals(other.CanonicalPhone)
            && IsDeleted.ValueEquals(other.IsDeleted)
            && Phone.ValueEquals(other.Phone)
            && Id.ValueEquals(other.Id)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && LastUpdatedOn.ValueEquals(other.LastUpdatedOn)
            && Source.ValueEquals(other.Source)
            && ExternalUrl.ValueEquals(other.ExternalUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Email);
        hash.AddValue(Meta);
        hash.AddValue(CanonicalPhone);
        hash.AddValue(IsDeleted);
        hash.AddValue(Phone);
        hash.AddValue(Id);
        hash.AddValue(CreatedOn);
        hash.AddValue(LastUpdatedOn);
        hash.AddValue(Source);
        hash.AddValue(ExternalUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
