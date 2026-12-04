using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactsResponseGetContact
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactAutomations")]
    public IReadOnlyList<ContactAutomation>? ContactAutomations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactLists")]
    public IReadOnlyList<ContactList>? ContactLists { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deals")]
    public IReadOnlyList<Deal>? Deals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldValues")]
    public IReadOnlyList<FieldValueContactsResponse>? FieldValues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoAddresses")]
    public IReadOnlyList<GeoAddress>? GeoAddresses { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoIps")]
    public IReadOnlyList<GeoIp>? GeoIps { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public ContactContactsResponseGetContact? Contact { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactsResponseGetContact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContactAutomations.ValueEquals(other.ContactAutomations)
            && ContactLists.ValueEquals(other.ContactLists)
            && Deals.ValueEquals(other.Deals)
            && FieldValues.ValueEquals(other.FieldValues)
            && GeoAddresses.ValueEquals(other.GeoAddresses)
            && GeoIps.ValueEquals(other.GeoIps)
            && Contact.ValueEquals(other.Contact)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContactAutomations);
        hash.AddValue(ContactLists);
        hash.AddValue(Deals);
        hash.AddValue(FieldValues);
        hash.AddValue(GeoAddresses);
        hash.AddValue(GeoIps);
        hash.AddValue(Contact);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
