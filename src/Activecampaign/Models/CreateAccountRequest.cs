using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Validation;
using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Models;

public record CreateAccountRequest
{
    /// <summary>
    /// Display name for the account
    /// </summary>
    [JsonPropertyName("account_name")]
    public required string AccountName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Custom domain (CNAME) for the account
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cname")]
    public string? Cname { get; init; }

    /// <summary>
    /// Contact or account owner name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Primary account email
    /// </summary>
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Notification email address for account-related alerts
    /// </summary>
    [JsonPropertyName("notification")]
    public required string Notification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Account language name (e.g. polish, dutch, english)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("language")]
    public string? Language { get; init; }

    /// <summary>
    /// IANA timezone identifier (e.g. Europe/Amsterdam, America/New_York)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// Deprecated. Use snapshot_id instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot")]
    public string? Snapshot { get; init; }

    /// <summary>
    /// Currency code (e.g. USD, PLN, EUR)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// Billing interval in months
    /// </summary>
    [JsonPropertyName("billing_interval")]
    public required int BillingInterval { get; init; }

    /// <summary>
    /// Product configuration. Array must be non-empty.
    /// </summary>
    [JsonPropertyName("products")]
    [MinLength(1)]
    public required IReadOnlyList<ChildAccountsProduct> Products
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Billing profile identifier. Go to update card/billing settings, copy the string_id from the URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profile")]
    public string? Profile { get; init; }

    /// <summary>
    /// ISO country code (e.g. US, PL, GB)
    /// </summary>
    [JsonPropertyName("country")]
    public string Country { get; init; } = "US";

    /// <summary>
    /// ID of the snapshot to clone from. Obtain from GET /api/child-account-snapshots/v1/ endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot_id")]
    public int? SnapshotId { get; init; }

    public virtual bool Equals(CreateAccountRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountName.ValueEquals(other.AccountName)
            && Cname.ValueEquals(other.Cname)
            && Name.ValueEquals(other.Name)
            && Email.ValueEquals(other.Email)
            && Notification.ValueEquals(other.Notification)
            && Language.ValueEquals(other.Language)
            && Timezone.ValueEquals(other.Timezone)
            && Snapshot.ValueEquals(other.Snapshot)
            && Currency.ValueEquals(other.Currency)
            && BillingInterval.ValueEquals(other.BillingInterval)
            && Products.ValueEquals(other.Products)
            && Profile.ValueEquals(other.Profile)
            && Country.ValueEquals(other.Country)
            && SnapshotId.ValueEquals(other.SnapshotId);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountName);
        hash.AddValue(Cname);
        hash.AddValue(Name);
        hash.AddValue(Email);
        hash.AddValue(Notification);
        hash.AddValue(Language);
        hash.AddValue(Timezone);
        hash.AddValue(Snapshot);
        hash.AddValue(Currency);
        hash.AddValue(BillingInterval);
        hash.AddValue(Products);
        hash.AddValue(Profile);
        hash.AddValue(Country);
        hash.AddValue(SnapshotId);

        return hash.ToHashCode();
    }
}
