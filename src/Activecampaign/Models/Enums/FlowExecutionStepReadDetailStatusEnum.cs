using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>WAITING_TO_START</c> - Waiting To Start</description></item>
///   <item><description><c>NOT_EXECUTED</c> - Not Executed</description></item>
///   <item><description><c>RUNNING</c> - Running</description></item>
///   <item><description><c>COMPLETED</c> - Completed</description></item>
///   <item><description><c>CANCELED</c> - Canceled</description></item>
///   <item><description><c>FAILED</c> - Failed</description></item>
///   <item><description><c>EXPIRED</c> - Expired</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlowExecutionStepReadDetailStatusEnum>))]
public sealed class FlowExecutionStepReadDetailStatusEnum : OpenStringEnum<FlowExecutionStepReadDetailStatusEnum>
{
    private FlowExecutionStepReadDetailStatusEnum(string value) : base(value)
    {
    }

    public static readonly FlowExecutionStepReadDetailStatusEnum WaitingToStart = new("WAITING_TO_START");

    public static readonly FlowExecutionStepReadDetailStatusEnum NotExecuted = new("NOT_EXECUTED");

    public static readonly FlowExecutionStepReadDetailStatusEnum Running = new("RUNNING");

    public static readonly FlowExecutionStepReadDetailStatusEnum Completed = new("COMPLETED");

    public static readonly FlowExecutionStepReadDetailStatusEnum Canceled = new("CANCELED");

    public static readonly FlowExecutionStepReadDetailStatusEnum Failed = new("FAILED");

    public static readonly FlowExecutionStepReadDetailStatusEnum Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onWaitingToStart,
        Func<TResult> onNotExecuted,
        Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onCanceled,
        Func<TResult> onFailed,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WaitingToStart => onWaitingToStart(),
            _ when this == NotExecuted => onNotExecuted(),
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Canceled => onCanceled(),
            _ when this == Failed => onFailed(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onWaitingToStart,
        Action onNotExecuted,
        Action onRunning,
        Action onCompleted,
        Action onCanceled,
        Action onFailed,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == WaitingToStart) onWaitingToStart();
        else if (this == NotExecuted) onNotExecuted();
        else if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Canceled) onCanceled();
        else if (this == Failed) onFailed();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
