using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>audio</c> - Audio</description></item>
///   <item><description><c>voice</c> - Voice</description></item>
///   <item><description><c>button</c> - Button</description></item>
///   <item><description><c>document</c> - Document</description></item>
///   <item><description><c>text</c> - Text</description></item>
///   <item><description><c>image</c> - Image</description></item>
///   <item><description><c>interactive</c> - Interactive</description></item>
///   <item><description><c>order</c> - Order</description></item>
///   <item><description><c>sticker</c> - Sticker</description></item>
///   <item><description><c>system</c> - System</description></item>
///   <item><description><c>unknown</c> - Unknown</description></item>
///   <item><description><c>video</c> - Video</description></item>
///   <item><description><c>unsupported</c> - Unsupported</description></item>
///   <item><description><c>location</c> - Location</description></item>
///   <item><description><c>contacts</c> - Contacts</description></item>
///   <item><description><c>template</c> - Template</description></item>
///   <item><description><c>reaction</c> - Reaction</description></item>
///   <item><description><c>ephemeral</c> - Ephemeral</description></item>
///   <item><description><c>request_welcome</c> - Request Welcome</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageTypeEnum>))]
public sealed class MessageTypeEnum : OpenStringEnum<MessageTypeEnum>
{
    private MessageTypeEnum(string value) : base(value)
    {
    }

    public static readonly MessageTypeEnum Audio = new("audio");

    public static readonly MessageTypeEnum Voice = new("voice");

    public static readonly MessageTypeEnum Button = new("button");

    public static readonly MessageTypeEnum Document = new("document");

    public static readonly MessageTypeEnum Text = new("text");

    public static readonly MessageTypeEnum Image = new("image");

    public static readonly MessageTypeEnum Interactive = new("interactive");

    public static readonly MessageTypeEnum Order = new("order");

    public static readonly MessageTypeEnum Sticker = new("sticker");

    public static readonly MessageTypeEnum System = new("system");

    public static readonly MessageTypeEnum Unknown = new("unknown");

    public static readonly MessageTypeEnum Video = new("video");

    public static readonly MessageTypeEnum Unsupported = new("unsupported");

    public static readonly MessageTypeEnum Location = new("location");

    public static readonly MessageTypeEnum Contacts = new("contacts");

    public static readonly MessageTypeEnum Template = new("template");

    public static readonly MessageTypeEnum Reaction = new("reaction");

    public static readonly MessageTypeEnum Ephemeral = new("ephemeral");

    public static readonly MessageTypeEnum RequestWelcome = new("request_welcome");

    public TResult Match<TResult>(Func<TResult> onAudio,
        Func<TResult> onVoice,
        Func<TResult> onButton,
        Func<TResult> onDocument,
        Func<TResult> onText,
        Func<TResult> onImage,
        Func<TResult> onInteractive,
        Func<TResult> onOrder,
        Func<TResult> onSticker,
        Func<TResult> onSystem,
        Func<TResult> onUnknown,
        Func<TResult> onVideo,
        Func<TResult> onUnsupported,
        Func<TResult> onLocation,
        Func<TResult> onContacts,
        Func<TResult> onTemplate,
        Func<TResult> onReaction,
        Func<TResult> onEphemeral,
        Func<TResult> onRequestWelcome,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Audio => onAudio(),
            _ when this == Voice => onVoice(),
            _ when this == Button => onButton(),
            _ when this == Document => onDocument(),
            _ when this == Text => onText(),
            _ when this == Image => onImage(),
            _ when this == Interactive => onInteractive(),
            _ when this == Order => onOrder(),
            _ when this == Sticker => onSticker(),
            _ when this == System => onSystem(),
            _ when this == Unknown => onUnknown(),
            _ when this == Video => onVideo(),
            _ when this == Unsupported => onUnsupported(),
            _ when this == Location => onLocation(),
            _ when this == Contacts => onContacts(),
            _ when this == Template => onTemplate(),
            _ when this == Reaction => onReaction(),
            _ when this == Ephemeral => onEphemeral(),
            _ when this == RequestWelcome => onRequestWelcome(),
            _ => otherwise(Value)
        };

    public void Match(Action onAudio,
        Action onVoice,
        Action onButton,
        Action onDocument,
        Action onText,
        Action onImage,
        Action onInteractive,
        Action onOrder,
        Action onSticker,
        Action onSystem,
        Action onUnknown,
        Action onVideo,
        Action onUnsupported,
        Action onLocation,
        Action onContacts,
        Action onTemplate,
        Action onReaction,
        Action onEphemeral,
        Action onRequestWelcome,
        Action<string> otherwise)
    {
        if (this == Audio) onAudio();
        else if (this == Voice) onVoice();
        else if (this == Button) onButton();
        else if (this == Document) onDocument();
        else if (this == Text) onText();
        else if (this == Image) onImage();
        else if (this == Interactive) onInteractive();
        else if (this == Order) onOrder();
        else if (this == Sticker) onSticker();
        else if (this == System) onSystem();
        else if (this == Unknown) onUnknown();
        else if (this == Video) onVideo();
        else if (this == Unsupported) onUnsupported();
        else if (this == Location) onLocation();
        else if (this == Contacts) onContacts();
        else if (this == Template) onTemplate();
        else if (this == Reaction) onReaction();
        else if (this == Ephemeral) onEphemeral();
        else if (this == RequestWelcome) onRequestWelcome();
        else otherwise(Value);
    }
}
