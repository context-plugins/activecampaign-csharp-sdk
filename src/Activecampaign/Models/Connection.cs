using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record Connection
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public string? Service { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalid")]
    public string? Externalid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isInternal")]
    public string? IsInternal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionType")]
    public string? ConnectionType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("syncStatus")]
    public string? SyncStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sync_request_time")]
    public JsonElement? SyncRequestTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sync_start_time")]
    public JsonElement? SyncStartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSync")]
    public JsonElement? LastSync { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logoUrl")]
    public string? LogoUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkUrl")]
    public string? LinkUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udate")]
    public string? Udate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialExpiration")]
    public JsonElement? CredentialExpiration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksConnection? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceName")]
    public string? ServiceName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Connection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Service.ValueEquals(other.Service)
            && Externalid.ValueEquals(other.Externalid)
            && Name.ValueEquals(other.Name)
            && IsInternal.ValueEquals(other.IsInternal)
            && ConnectionType.ValueEquals(other.ConnectionType)
            && Status.ValueEquals(other.Status)
            && SyncStatus.ValueEquals(other.SyncStatus)
            && SyncRequestTime.ValueEquals(other.SyncRequestTime)
            && SyncStartTime.ValueEquals(other.SyncStartTime)
            && LastSync.ValueEquals(other.LastSync)
            && LogoUrl.ValueEquals(other.LogoUrl)
            && LinkUrl.ValueEquals(other.LinkUrl)
            && Cdate.ValueEquals(other.Cdate)
            && Udate.ValueEquals(other.Udate)
            && CredentialExpiration.ValueEquals(other.CredentialExpiration)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && ServiceName.ValueEquals(other.ServiceName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Service);
        hash.AddValue(Externalid);
        hash.AddValue(Name);
        hash.AddValue(IsInternal);
        hash.AddValue(ConnectionType);
        hash.AddValue(Status);
        hash.AddValue(SyncStatus);
        hash.AddValue(SyncRequestTime);
        hash.AddValue(SyncStartTime);
        hash.AddValue(LastSync);
        hash.AddValue(LogoUrl);
        hash.AddValue(LinkUrl);
        hash.AddValue(Cdate);
        hash.AddValue(Udate);
        hash.AddValue(CredentialExpiration);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(ServiceName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
