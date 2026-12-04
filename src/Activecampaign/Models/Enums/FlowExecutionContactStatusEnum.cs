using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>READY</c> - Ready</description></item>
///   <item><description><c>RUNNING</c> - Running</description></item>
///   <item><description><c>COMPLETED</c> - Completed</description></item>
///   <item><description><c>CANCELED</c> - Canceled</description></item>
///   <item><description><c>EXPIRED</c> - Expired</description></item>
///   <item><description><c>FAILED</c> - Failed</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlowExecutionContactStatusEnum>))]
public sealed class FlowExecutionContactStatusEnum : OpenStringEnum<FlowExecutionContactStatusEnum>
{
    private FlowExecutionContactStatusEnum(string value) : base(value)
    {
    }

    public static readonly FlowExecutionContactStatusEnum Ready = new("READY");

    public static readonly FlowExecutionContactStatusEnum Running = new("RUNNING");

    public static readonly FlowExecutionContactStatusEnum Completed = new("COMPLETED");

    public static readonly FlowExecutionContactStatusEnum Canceled = new("CANCELED");

    public static readonly FlowExecutionContactStatusEnum Expired = new("EXPIRED");

    public static readonly FlowExecutionContactStatusEnum Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onReady,
        Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onCanceled,
        Func<TResult> onExpired,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Canceled => onCanceled(),
            _ when this == Expired => onExpired(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady,
        Action onRunning,
        Action onCompleted,
        Action onCanceled,
        Action onExpired,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Canceled) onCanceled();
        else if (this == Expired) onExpired();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
