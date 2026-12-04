using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>BUTTONS</c> - Buttons</description></item>
///   <item><description><c>LIST</c> - List</description></item>
///   <item><description><c>EMOJIS</c> - Emojis</description></item>
///   <item><description><c>NUMBERS</c> - Numbers</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnswerOptionsRenderEnum>))]
public sealed class AnswerOptionsRenderEnum : OpenStringEnum<AnswerOptionsRenderEnum>
{
    private AnswerOptionsRenderEnum(string value) : base(value)
    {
    }

    public static readonly AnswerOptionsRenderEnum Buttons = new("BUTTONS");

    public static readonly AnswerOptionsRenderEnum List = new("LIST");

    public static readonly AnswerOptionsRenderEnum Emojis = new("EMOJIS");

    public static readonly AnswerOptionsRenderEnum Numbers = new("NUMBERS");

    public TResult Match<TResult>(Func<TResult> onButtons,
        Func<TResult> onList,
        Func<TResult> onEmojis,
        Func<TResult> onNumbers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Buttons => onButtons(),
            _ when this == List => onList(),
            _ when this == Emojis => onEmojis(),
            _ when this == Numbers => onNumbers(),
            _ => otherwise(Value)
        };

    public void Match(Action onButtons, Action onList, Action onEmojis, Action onNumbers, Action<string> otherwise)
    {
        if (this == Buttons) onButtons();
        else if (this == List) onList();
        else if (this == Emojis) onEmojis();
        else if (this == Numbers) onNumbers();
        else otherwise(Value);
    }
}
