using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>ANY</c> - Any</description></item>
///   <item><description><c>FREE_TEXT</c> - Free Text</description></item>
///   <item><description><c>SINGLE_OPTION</c> - Single Option</description></item>
///   <item><description><c>NUMBER</c> - Number</description></item>
///   <item><description><c>URL</c> - Url</description></item>
///   <item><description><c>EMAIL</c> - Email</description></item>
///   <item><description><c>FILE</c> - File</description></item>
///   <item><description><c>DOCUMENT</c> - Document</description></item>
///   <item><description><c>VIDEO</c> - Video</description></item>
///   <item><description><c>IMAGE</c> - Image</description></item>
///   <item><description><c>PHONE</c> - Phone</description></item>
///   <item><description><c>DATE</c> - Date</description></item>
///   <item><description><c>TIME</c> - Time</description></item>
///   <item><description><c>DATETIME</c> - Datetime</description></item>
///   <item><description><c>BOOL</c> - Bool</description></item>
///   <item><description><c>LOCATION</c> - Location</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnswerTypeEnum>))]
public sealed class AnswerTypeEnum : OpenStringEnum<AnswerTypeEnum>
{
    private AnswerTypeEnum(string value) : base(value)
    {
    }

    public static readonly AnswerTypeEnum Any = new("ANY");

    public static readonly AnswerTypeEnum FreeText = new("FREE_TEXT");

    public static readonly AnswerTypeEnum SingleOption = new("SINGLE_OPTION");

    public static readonly AnswerTypeEnum Number = new("NUMBER");

    public static readonly AnswerTypeEnum Url = new("URL");

    public static readonly AnswerTypeEnum Email = new("EMAIL");

    public static readonly AnswerTypeEnum File = new("FILE");

    public static readonly AnswerTypeEnum Document = new("DOCUMENT");

    public static readonly AnswerTypeEnum Video = new("VIDEO");

    public static readonly AnswerTypeEnum Image = new("IMAGE");

    public static readonly AnswerTypeEnum Phone = new("PHONE");

    public static readonly AnswerTypeEnum Date = new("DATE");

    public static readonly AnswerTypeEnum Time = new("TIME");

    public static readonly AnswerTypeEnum Datetime = new("DATETIME");

    public static readonly AnswerTypeEnum Bool = new("BOOL");

    public static readonly AnswerTypeEnum Location = new("LOCATION");

    public TResult Match<TResult>(Func<TResult> onAny,
        Func<TResult> onFreeText,
        Func<TResult> onSingleOption,
        Func<TResult> onNumber,
        Func<TResult> onUrl,
        Func<TResult> onEmail,
        Func<TResult> onFile,
        Func<TResult> onDocument,
        Func<TResult> onVideo,
        Func<TResult> onImage,
        Func<TResult> onPhone,
        Func<TResult> onDate,
        Func<TResult> onTime,
        Func<TResult> onDatetime,
        Func<TResult> onBool,
        Func<TResult> onLocation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Any => onAny(),
            _ when this == FreeText => onFreeText(),
            _ when this == SingleOption => onSingleOption(),
            _ when this == Number => onNumber(),
            _ when this == Url => onUrl(),
            _ when this == Email => onEmail(),
            _ when this == File => onFile(),
            _ when this == Document => onDocument(),
            _ when this == Video => onVideo(),
            _ when this == Image => onImage(),
            _ when this == Phone => onPhone(),
            _ when this == Date => onDate(),
            _ when this == Time => onTime(),
            _ when this == Datetime => onDatetime(),
            _ when this == Bool => onBool(),
            _ when this == Location => onLocation(),
            _ => otherwise(Value)
        };

    public void Match(Action onAny,
        Action onFreeText,
        Action onSingleOption,
        Action onNumber,
        Action onUrl,
        Action onEmail,
        Action onFile,
        Action onDocument,
        Action onVideo,
        Action onImage,
        Action onPhone,
        Action onDate,
        Action onTime,
        Action onDatetime,
        Action onBool,
        Action onLocation,
        Action<string> otherwise)
    {
        if (this == Any) onAny();
        else if (this == FreeText) onFreeText();
        else if (this == SingleOption) onSingleOption();
        else if (this == Number) onNumber();
        else if (this == Url) onUrl();
        else if (this == Email) onEmail();
        else if (this == File) onFile();
        else if (this == Document) onDocument();
        else if (this == Video) onVideo();
        else if (this == Image) onImage();
        else if (this == Phone) onPhone();
        else if (this == Date) onDate();
        else if (this == Time) onTime();
        else if (this == Datetime) onDatetime();
        else if (this == Bool) onBool();
        else if (this == Location) onLocation();
        else otherwise(Value);
    }
}
