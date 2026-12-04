using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record WhatsAppTemplateRead
{
    [JsonPropertyName("name")]
    [MaxLength(120)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>af</c> - Afrikaans</description></item>
    ///   <item><description><c>sq</c> - Albanian</description></item>
    ///   <item><description><c>ar</c> - Arabic</description></item>
    ///   <item><description><c>az</c> - Azerbaijani</description></item>
    ///   <item><description><c>bn</c> - Bengali</description></item>
    ///   <item><description><c>bg</c> - Bulgarian</description></item>
    ///   <item><description><c>ca</c> - Catalan</description></item>
    ///   <item><description><c>zh_CN</c> - Chinese (CHN)</description></item>
    ///   <item><description><c>zh_HK</c> - Chinese (HKG)</description></item>
    ///   <item><description><c>zh_TW</c> - Chinese (TAI)</description></item>
    ///   <item><description><c>hr</c> - Croatian</description></item>
    ///   <item><description><c>cs</c> - Czech</description></item>
    ///   <item><description><c>da</c> - Danish</description></item>
    ///   <item><description><c>nl</c> - Dutch</description></item>
    ///   <item><description><c>en</c> - English</description></item>
    ///   <item><description><c>en_GB</c> - English (UK)</description></item>
    ///   <item><description><c>en_US</c> - English (US)</description></item>
    ///   <item><description><c>et</c> - Estonian</description></item>
    ///   <item><description><c>fil</c> - Filipino</description></item>
    ///   <item><description><c>fi</c> - Finnish</description></item>
    ///   <item><description><c>fr</c> - French</description></item>
    ///   <item><description><c>ka</c> - Georgian</description></item>
    ///   <item><description><c>de</c> - German</description></item>
    ///   <item><description><c>el</c> - Greek</description></item>
    ///   <item><description><c>gu</c> - Gujarati</description></item>
    ///   <item><description><c>ha</c> - Hausa</description></item>
    ///   <item><description><c>he</c> - Hebrew</description></item>
    ///   <item><description><c>hi</c> - Hindi</description></item>
    ///   <item><description><c>hu</c> - Hungarian</description></item>
    ///   <item><description><c>id</c> - Indonesian</description></item>
    ///   <item><description><c>ga</c> - Irish</description></item>
    ///   <item><description><c>it</c> - Italian</description></item>
    ///   <item><description><c>ja</c> - Japanese</description></item>
    ///   <item><description><c>kn</c> - Kannada</description></item>
    ///   <item><description><c>kk</c> - Kazakh</description></item>
    ///   <item><description><c>rw_RW</c> - Kinyarwanda</description></item>
    ///   <item><description><c>ko</c> - Korean</description></item>
    ///   <item><description><c>ky_KG</c> - Kyrgyz (Kyrgyzstan)</description></item>
    ///   <item><description><c>lo</c> - Lao</description></item>
    ///   <item><description><c>lv</c> - Latvian</description></item>
    ///   <item><description><c>lt</c> - Lithuanian</description></item>
    ///   <item><description><c>mk</c> - Macedonian</description></item>
    ///   <item><description><c>ms</c> - Malay</description></item>
    ///   <item><description><c>ml</c> - Malayalam</description></item>
    ///   <item><description><c>mr</c> - Marathi</description></item>
    ///   <item><description><c>nb</c> - Norwegian</description></item>
    ///   <item><description><c>fa</c> - Persian</description></item>
    ///   <item><description><c>pl</c> - Polish</description></item>
    ///   <item><description><c>pt_BR</c> - Portuguese (BR)</description></item>
    ///   <item><description><c>pt_PT</c> - Portuguese (POR)</description></item>
    ///   <item><description><c>pa</c> - Punjabi</description></item>
    ///   <item><description><c>ro</c> - Romanian</description></item>
    ///   <item><description><c>ru</c> - Russian</description></item>
    ///   <item><description><c>sr</c> - Serbian</description></item>
    ///   <item><description><c>sk</c> - Slovak</description></item>
    ///   <item><description><c>sl</c> - Slovenian</description></item>
    ///   <item><description><c>es</c> - Spanish</description></item>
    ///   <item><description><c>es_AR</c> - Spanish (ARG)</description></item>
    ///   <item><description><c>es_ES</c> - Spanish (SPA)</description></item>
    ///   <item><description><c>es_MX</c> - Spanish (MEX)</description></item>
    ///   <item><description><c>sw</c> - Swahili</description></item>
    ///   <item><description><c>sv</c> - Swedish</description></item>
    ///   <item><description><c>ta</c> - Tamil</description></item>
    ///   <item><description><c>te</c> - Telugu</description></item>
    ///   <item><description><c>th</c> - Thai</description></item>
    ///   <item><description><c>tr</c> - Turkish</description></item>
    ///   <item><description><c>uk</c> - Ukrainian</description></item>
    ///   <item><description><c>ur</c> - Urdu</description></item>
    ///   <item><description><c>uz</c> - Uzbek</description></item>
    ///   <item><description><c>vi</c> - Vietnamese</description></item>
    ///   <item><description><c>zu</c> - Zulu</description></item>
    /// </list>
    /// </summary>
    [JsonPropertyName("language")]
    public required LanguageEnum Language
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("components")]
    public JsonElement? Components { get; init; }

    /// <summary>
    /// The UUID of the WhatsApp Template to be sent.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>ACCOUNT_UPDATE</c> - Account Update</description></item>
    ///   <item><description><c>PAYMENT_UPDATE</c> - Payment Update</description></item>
    ///   <item><description><c>PERSONAL_FINANCE_UPDATE</c> - Personal Finance Update</description></item>
    ///   <item><description><c>SHIPPING_UPDATE</c> - Shipping Update</description></item>
    ///   <item><description><c>RESERVATION_UPDATE</c> - Reservation Update</description></item>
    ///   <item><description><c>ISSUE_RESOLUTION</c> - Issue Resolution</description></item>
    ///   <item><description><c>APPOINTMENT_UPDATE</c> - Appointment Update</description></item>
    ///   <item><description><c>TRANSPORTATION_UPDATE</c> - Transportation Update</description></item>
    ///   <item><description><c>TICKET_UPDATE</c> - Ticket Update</description></item>
    ///   <item><description><c>ALERT_UPDATE</c> - Alert Update</description></item>
    ///   <item><description><c>AUTO_REPLY</c> - Auto Reply</description></item>
    ///   <item><description><c>TRANSACTIONAL</c> - Transactional</description></item>
    ///   <item><description><c>MARKETING</c> - Marketing</description></item>
    ///   <item><description><c>OTP</c> - Otp</description></item>
    ///   <item><description><c>AUTHENTICATION</c> - Authentication</description></item>
    ///   <item><description><c>UTILITY</c> - Utility</description></item>
    /// </list>
    /// </summary>
    [JsonPropertyName("category")]
    public required CategoryEnum Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>draft</c> - Draft</description></item>
    ///   <item><description><c>approved</c> - Approved</description></item>
    ///   <item><description><c>in_appeal</c> - In Appeal</description></item>
    ///   <item><description><c>pending</c> - Pending</description></item>
    ///   <item><description><c>rejected</c> - Rejected</description></item>
    ///   <item><description><c>pending_deletion</c> - Pending Deletion</description></item>
    ///   <item><description><c>deleted</c> - Deleted</description></item>
    ///   <item><description><c>disabled</c> - Disabled</description></item>
    ///   <item><description><c>submitted</c> - Submitted</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public WhatsAppTemplateStatusEnum? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rejected_reason")]
    public string? RejectedReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_deleted")]
    public bool? IsDeleted { get; init; }

    /// <summary>
    /// The ID of the WhatsApp Channel that the WhatsApp Template is for.
    /// </summary>
    [JsonPropertyName("channel")]
    public required SimpleChannel Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_sample")]
    public bool? IsSample { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("show_in_sandbox")]
    public bool? ShowInSandbox { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WhatsAppTemplateRead? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Language.ValueEquals(other.Language)
            && Components.ValueEquals(other.Components)
            && Id.ValueEquals(other.Id)
            && Category.ValueEquals(other.Category)
            && Status.ValueEquals(other.Status)
            && RejectedReason.ValueEquals(other.RejectedReason)
            && IsDeleted.ValueEquals(other.IsDeleted)
            && Channel.ValueEquals(other.Channel)
            && IsSample.ValueEquals(other.IsSample)
            && ShowInSandbox.ValueEquals(other.ShowInSandbox)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Language);
        hash.AddValue(Components);
        hash.AddValue(Id);
        hash.AddValue(Category);
        hash.AddValue(Status);
        hash.AddValue(RejectedReason);
        hash.AddValue(IsDeleted);
        hash.AddValue(Channel);
        hash.AddValue(IsSample);
        hash.AddValue(ShowInSandbox);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
