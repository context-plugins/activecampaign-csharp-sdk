using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>URL</c> - Url</description></item>
///   <item><description><c>UPLOAD</c> - Upload</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BodyFileTypeEnum>))]
public sealed class BodyFileTypeEnum : OpenStringEnum<BodyFileTypeEnum>
{
    private BodyFileTypeEnum(string value) : base(value)
    {
    }

    public static readonly BodyFileTypeEnum Url = new("URL");

    public static readonly BodyFileTypeEnum Upload = new("UPLOAD");

    public TResult Match<TResult>(Func<TResult> onUrl, Func<TResult> onUpload, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Url => onUrl(),
            _ when this == Upload => onUpload(),
            _ => otherwise(Value)
        };

    public void Match(Action onUrl, Action onUpload, Action<string> otherwise)
    {
        if (this == Url) onUrl();
        else if (this == Upload) onUpload();
        else otherwise(Value);
    }
}
