using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record PlusAppend
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public string? Contact { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_updated_rapleaf")]
    public JsonElement? LastUpdatedRapleaf { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_updated_fliptop")]
    public JsonElement? LastUpdatedFliptop { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_updated_fullcontact")]
    public JsonElement? LastUpdatedFullcontact { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("membershipsFacebook")]
    public string? MembershipsFacebook { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("membershipsTwitter")]
    public string? MembershipsTwitter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("membershipsLinkedin")]
    public string? MembershipsLinkedin { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksWithContact? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PlusAppend? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Contact.ValueEquals(other.Contact)
            && LastUpdatedRapleaf.ValueEquals(other.LastUpdatedRapleaf)
            && LastUpdatedFliptop.ValueEquals(other.LastUpdatedFliptop)
            && LastUpdatedFullcontact.ValueEquals(other.LastUpdatedFullcontact)
            && ImageUrl.ValueEquals(other.ImageUrl)
            && MembershipsFacebook.ValueEquals(other.MembershipsFacebook)
            && MembershipsTwitter.ValueEquals(other.MembershipsTwitter)
            && MembershipsLinkedin.ValueEquals(other.MembershipsLinkedin)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Contact);
        hash.AddValue(LastUpdatedRapleaf);
        hash.AddValue(LastUpdatedFliptop);
        hash.AddValue(LastUpdatedFullcontact);
        hash.AddValue(ImageUrl);
        hash.AddValue(MembershipsFacebook);
        hash.AddValue(MembershipsTwitter);
        hash.AddValue(MembershipsLinkedin);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
