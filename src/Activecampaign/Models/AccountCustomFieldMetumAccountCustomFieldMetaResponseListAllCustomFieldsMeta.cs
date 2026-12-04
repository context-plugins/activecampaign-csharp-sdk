using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record AccountCustomFieldMetumAccountCustomFieldMetaResponseListAllCustomFieldsMeta
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldLabel")]
    public string? FieldLabel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldType")]
    public string? FieldType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldOptions")]
    public JsonElement? FieldOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldDefault")]
    public int? FieldDefault { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldDefaultCurrency")]
    public JsonElement? FieldDefaultCurrency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isFormVisible")]
    public int? IsFormVisible { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isRequired")]
    public int? IsRequired { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayOrder")]
    public int? DisplayOrder { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personalization")]
    public string? Personalization { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("knownFieldId")]
    public JsonElement? KnownFieldId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hideFieldFlag")]
    public int? HideFieldFlag { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdTimestamp")]
    public string? CreatedTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedTimestamp")]
    public string? UpdatedTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksAccountCustomFieldMetum? Links { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AccountCustomFieldMetumAccountCustomFieldMetaResponseListAllCustomFieldsMeta? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && FieldLabel.ValueEquals(other.FieldLabel)
            && FieldType.ValueEquals(other.FieldType)
            && FieldOptions.ValueEquals(other.FieldOptions)
            && FieldDefault.ValueEquals(other.FieldDefault)
            && FieldDefaultCurrency.ValueEquals(other.FieldDefaultCurrency)
            && IsFormVisible.ValueEquals(other.IsFormVisible)
            && IsRequired.ValueEquals(other.IsRequired)
            && DisplayOrder.ValueEquals(other.DisplayOrder)
            && Personalization.ValueEquals(other.Personalization)
            && KnownFieldId.ValueEquals(other.KnownFieldId)
            && HideFieldFlag.ValueEquals(other.HideFieldFlag)
            && CreatedTimestamp.ValueEquals(other.CreatedTimestamp)
            && UpdatedTimestamp.ValueEquals(other.UpdatedTimestamp)
            && Links.ValueEquals(other.Links)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(FieldLabel);
        hash.AddValue(FieldType);
        hash.AddValue(FieldOptions);
        hash.AddValue(FieldDefault);
        hash.AddValue(FieldDefaultCurrency);
        hash.AddValue(IsFormVisible);
        hash.AddValue(IsRequired);
        hash.AddValue(DisplayOrder);
        hash.AddValue(Personalization);
        hash.AddValue(KnownFieldId);
        hash.AddValue(HideFieldFlag);
        hash.AddValue(CreatedTimestamp);
        hash.AddValue(UpdatedTimestamp);
        hash.AddValue(Links);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
