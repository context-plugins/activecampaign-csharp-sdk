using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Validation;
using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Models;

public record PatchedContactEdit
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phone")]
    [MaxLength(30)]
    public string? Phone { get; init; }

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
    [JsonPropertyName("external_url")]
    [MaxLength(200)]
    [Format(FormatKind.Uri)]
    public string? ExternalUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_deleted")]
    public bool? IsDeleted { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public string? Source { get; init; } = "website";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notes")]
    public IReadOnlyList<ContactNote>? Notes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_on")]
    public DateTimeOffset? CreatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<ContactTagWhatsAppFlowsApi>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("external_id")]
    public string? ExternalId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("native_id")]
    public string? NativeId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("default_assignees")]
    public IReadOnlyList<int>? DefaultAssignees { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact_import")]
    public Guid? ContactImport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("default_channel")]
    public int? DefaultChannel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wa_id")]
    public string? WaId { get; init; }

    /// <summary>
    /// If true, the <c>tags</c> will be overwritten with the new value. If false, the new value will be merged with the existing value. Default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overwrite_tags")]
    public bool? OverwriteTags { get; init; } = false;

    /// <summary>
    /// If true, the <c>default_assignees</c> will be overwritten with the new value. If false, the new value will be merged with the existing value. Default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overwrite_default_assignees")]
    public bool? OverwriteDefaultAssignees { get; init; } = false;

    /// <summary>
    /// If true, the <c>meta</c> field will be overwritten with the new value. If false, the new value will be merged with the existing value. Default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overwrite_meta")]
    public bool? OverwriteMeta { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PatchedContactEdit? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Phone.ValueEquals(other.Phone)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Email.ValueEquals(other.Email)
            && Meta.ValueEquals(other.Meta)
            && ExternalUrl.ValueEquals(other.ExternalUrl)
            && IsDeleted.ValueEquals(other.IsDeleted)
            && Id.ValueEquals(other.Id)
            && Source.ValueEquals(other.Source)
            && Notes.ValueEquals(other.Notes)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && Tags.ValueEquals(other.Tags)
            && ExternalId.ValueEquals(other.ExternalId)
            && NativeId.ValueEquals(other.NativeId)
            && DefaultAssignees.ValueEquals(other.DefaultAssignees)
            && ContactImport.ValueEquals(other.ContactImport)
            && DefaultChannel.ValueEquals(other.DefaultChannel)
            && WaId.ValueEquals(other.WaId)
            && OverwriteTags.ValueEquals(other.OverwriteTags)
            && OverwriteDefaultAssignees.ValueEquals(other.OverwriteDefaultAssignees)
            && OverwriteMeta.ValueEquals(other.OverwriteMeta)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Phone);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Email);
        hash.AddValue(Meta);
        hash.AddValue(ExternalUrl);
        hash.AddValue(IsDeleted);
        hash.AddValue(Id);
        hash.AddValue(Source);
        hash.AddValue(Notes);
        hash.AddValue(CreatedOn);
        hash.AddValue(Tags);
        hash.AddValue(ExternalId);
        hash.AddValue(NativeId);
        hash.AddValue(DefaultAssignees);
        hash.AddValue(ContactImport);
        hash.AddValue(DefaultChannel);
        hash.AddValue(WaId);
        hash.AddValue(OverwriteTags);
        hash.AddValue(OverwriteDefaultAssignees);
        hash.AddValue(OverwriteMeta);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
