using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record AccountCustomFieldMetumAccountCustomFieldMetaRequest
{
    /// <summary>
    /// Name of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldLabel")]
    public string? FieldLabel { get; init; }

    /// <summary>
    /// Options for the field. Only necessary if field_type is dropdown, multiselect, radio, or checkbox.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldOptions")]
    public IReadOnlyList<string>? FieldOptions { get; init; }

    /// <summary>
    /// Default value of the field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldDefault")]
    public string? FieldDefault { get; init; }

    /// <summary>
    /// Whether or not the field is visible on forms
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isFormVisible")]
    public bool? IsFormVisible { get; init; }

    /// <summary>
    /// Order for displaying the field on Manage Fields page and deal profiles
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayOrder")]
    public int? DisplayOrder { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AccountCustomFieldMetumAccountCustomFieldMetaRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FieldLabel.ValueEquals(other.FieldLabel)
            && FieldOptions.ValueEquals(other.FieldOptions)
            && FieldDefault.ValueEquals(other.FieldDefault)
            && IsFormVisible.ValueEquals(other.IsFormVisible)
            && DisplayOrder.ValueEquals(other.DisplayOrder)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FieldLabel);
        hash.AddValue(FieldOptions);
        hash.AddValue(FieldDefault);
        hash.AddValue(IsFormVisible);
        hash.AddValue(DisplayOrder);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
