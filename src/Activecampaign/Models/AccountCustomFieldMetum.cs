using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record AccountCustomFieldMetum
{
    /// <summary>
    /// Name of the field
    /// </summary>
    [JsonPropertyName("fieldLabel")]
    public required string FieldLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of field. Possible values are: <c>text</c>, <c>textarea</c>, <c>date</c>, <c>datetime</c>, <c>dropdown</c>, <c>multiselect</c>, <c>radio</c>, <c>checkbox</c>, <c>hidden</c>, <c>currency</c>, or <c>number</c>.
    /// </summary>
    [JsonPropertyName("fieldType")]
    public required string FieldType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Options for the field. Only necessary if <c>field_type</c> is <c>dropdown</c>, <c>multiselect</c>, <c>radio</c>, or <c>checkbox</c>.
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
    /// The 3-letter currency code of the default currency for the field. Only necessary if <c>field_type</c> is <c>currency</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldDefaultCurrency")]
    public string? FieldDefaultCurrency { get; init; }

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

    public virtual bool Equals(AccountCustomFieldMetum? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FieldLabel.ValueEquals(other.FieldLabel)
            && FieldType.ValueEquals(other.FieldType)
            && FieldOptions.ValueEquals(other.FieldOptions)
            && FieldDefault.ValueEquals(other.FieldDefault)
            && FieldDefaultCurrency.ValueEquals(other.FieldDefaultCurrency)
            && IsFormVisible.ValueEquals(other.IsFormVisible)
            && DisplayOrder.ValueEquals(other.DisplayOrder)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FieldLabel);
        hash.AddValue(FieldType);
        hash.AddValue(FieldOptions);
        hash.AddValue(FieldDefault);
        hash.AddValue(FieldDefaultCurrency);
        hash.AddValue(IsFormVisible);
        hash.AddValue(DisplayOrder);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
