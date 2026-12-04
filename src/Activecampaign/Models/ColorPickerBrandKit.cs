using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ColorPickerBrandKit
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domain")]
    public string? Domain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brandkitName")]
    public string? BrandkitName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shortDescription")]
    public string? ShortDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("longDescription")]
    public string? LongDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("employeeCountRange")]
    public string? EmployeeCountRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("foundedYear")]
    public int? FoundedYear { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companyStructure")]
    public string? CompanyStructure { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companyLocation")]
    public CompanyLocation? CompanyLocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industries")]
    public IReadOnlyList<JsonElement>? Industries { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public IReadOnlyList<JsonElement>? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logos")]
    public IReadOnlyList<JsonElement>? Logos { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("symbols")]
    public IReadOnlyList<JsonElement>? Symbols { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icons")]
    public IReadOnlyList<JsonElement>? Icons { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("colors")]
    public Colors? Colors { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fonts")]
    public Fonts? Fonts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("templateIds")]
    public IReadOnlyList<JsonElement>? TemplateIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPrimary")]
    public bool? IsPrimary { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("language")]
    public string? Language { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ColorPickerBrandKit? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Domain.ValueEquals(other.Domain)
            && BrandkitName.ValueEquals(other.BrandkitName)
            && Name.ValueEquals(other.Name)
            && ShortDescription.ValueEquals(other.ShortDescription)
            && LongDescription.ValueEquals(other.LongDescription)
            && EmployeeCountRange.ValueEquals(other.EmployeeCountRange)
            && FoundedYear.ValueEquals(other.FoundedYear)
            && CompanyStructure.ValueEquals(other.CompanyStructure)
            && CompanyLocation.ValueEquals(other.CompanyLocation)
            && Industries.ValueEquals(other.Industries)
            && Links.ValueEquals(other.Links)
            && Logos.ValueEquals(other.Logos)
            && Symbols.ValueEquals(other.Symbols)
            && Icons.ValueEquals(other.Icons)
            && Colors.ValueEquals(other.Colors)
            && Fonts.ValueEquals(other.Fonts)
            && TemplateIds.ValueEquals(other.TemplateIds)
            && IsPrimary.ValueEquals(other.IsPrimary)
            && Language.ValueEquals(other.Language)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Domain);
        hash.AddValue(BrandkitName);
        hash.AddValue(Name);
        hash.AddValue(ShortDescription);
        hash.AddValue(LongDescription);
        hash.AddValue(EmployeeCountRange);
        hash.AddValue(FoundedYear);
        hash.AddValue(CompanyStructure);
        hash.AddValue(CompanyLocation);
        hash.AddValue(Industries);
        hash.AddValue(Links);
        hash.AddValue(Logos);
        hash.AddValue(Symbols);
        hash.AddValue(Icons);
        hash.AddValue(Colors);
        hash.AddValue(Fonts);
        hash.AddValue(TemplateIds);
        hash.AddValue(IsPrimary);
        hash.AddValue(Language);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
