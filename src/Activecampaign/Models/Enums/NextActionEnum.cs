using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>ANY_RESPONSE</c> - Any Response</description></item>
///   <item><description><c>BUTTON_RESPONSE</c> - Button Response</description></item>
///   <item><description><c>CONTINUE</c> - Continue</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NextActionEnum>))]
public sealed class NextActionEnum : OpenStringEnum<NextActionEnum>
{
    private NextActionEnum(string value) : base(value)
    {
    }

    public static readonly NextActionEnum AnyResponse = new("ANY_RESPONSE");

    public static readonly NextActionEnum ButtonResponse = new("BUTTON_RESPONSE");

    public static readonly NextActionEnum Continue = new("CONTINUE");

    public TResult Match<TResult>(Func<TResult> onAnyResponse,
        Func<TResult> onButtonResponse,
        Func<TResult> onContinue,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AnyResponse => onAnyResponse(),
            _ when this == ButtonResponse => onButtonResponse(),
            _ when this == Continue => onContinue(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnyResponse, Action onButtonResponse, Action onContinue, Action<string> otherwise)
    {
        if (this == AnyResponse) onAnyResponse();
        else if (this == ButtonResponse) onButtonResponse();
        else if (this == Continue) onContinue();
        else otherwise(Value);
    }
}
