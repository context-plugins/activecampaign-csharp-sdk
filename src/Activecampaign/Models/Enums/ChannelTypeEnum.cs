using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>WHATSAPP</c> - Whatsapp</description></item>
///   <item><description><c>EMAIL</c> - Email</description></item>
///   <item><description><c>INSTAGRAM</c> - Instagram</description></item>
///   <item><description><c>FB_MESSENGER</c> - Fb Messenger</description></item>
///   <item><description><c>TELEGRAM</c> - Telegram</description></item>
///   <item><description><c>SMS</c> - Sms</description></item>
///   <item><description><c>VOICE</c> - Voice</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelTypeEnum>))]
public sealed class ChannelTypeEnum : OpenStringEnum<ChannelTypeEnum>
{
    private ChannelTypeEnum(string value) : base(value)
    {
    }

    public static readonly ChannelTypeEnum Whatsapp = new("WHATSAPP");

    public static readonly ChannelTypeEnum Email = new("EMAIL");

    public static readonly ChannelTypeEnum Instagram = new("INSTAGRAM");

    public static readonly ChannelTypeEnum FbMessenger = new("FB_MESSENGER");

    public static readonly ChannelTypeEnum Telegram = new("TELEGRAM");

    public static readonly ChannelTypeEnum Sms = new("SMS");

    public static readonly ChannelTypeEnum Voice = new("VOICE");

    public TResult Match<TResult>(Func<TResult> onWhatsapp,
        Func<TResult> onEmail,
        Func<TResult> onInstagram,
        Func<TResult> onFbMessenger,
        Func<TResult> onTelegram,
        Func<TResult> onSms,
        Func<TResult> onVoice,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Whatsapp => onWhatsapp(),
            _ when this == Email => onEmail(),
            _ when this == Instagram => onInstagram(),
            _ when this == FbMessenger => onFbMessenger(),
            _ when this == Telegram => onTelegram(),
            _ when this == Sms => onSms(),
            _ when this == Voice => onVoice(),
            _ => otherwise(Value)
        };

    public void Match(Action onWhatsapp,
        Action onEmail,
        Action onInstagram,
        Action onFbMessenger,
        Action onTelegram,
        Action onSms,
        Action onVoice,
        Action<string> otherwise)
    {
        if (this == Whatsapp) onWhatsapp();
        else if (this == Email) onEmail();
        else if (this == Instagram) onInstagram();
        else if (this == FbMessenger) onFbMessenger();
        else if (this == Telegram) onTelegram();
        else if (this == Sms) onSms();
        else if (this == Voice) onVoice();
        else otherwise(Value);
    }
}
