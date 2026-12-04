using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>PROCESSING</c> - Processing</description></item>
///   <item><description><c>READY</c> - Ready</description></item>
///   <item><description><c>AWAITING_CONFIRMATION</c> - Awaiting Confirmation</description></item>
///   <item><description><c>CONFIRMED</c> - Confirmed</description></item>
///   <item><description><c>STARTING</c> - Starting</description></item>
///   <item><description><c>RUNNING</c> - Running</description></item>
///   <item><description><c>COMPLETED</c> - Completed</description></item>
///   <item><description><c>CANCELED</c> - Canceled</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlowExecutionStatusEnum>))]
public sealed class FlowExecutionStatusEnum : OpenStringEnum<FlowExecutionStatusEnum>
{
    private FlowExecutionStatusEnum(string value) : base(value)
    {
    }

    public static readonly FlowExecutionStatusEnum Processing = new("PROCESSING");

    public static readonly FlowExecutionStatusEnum Ready = new("READY");

    public static readonly FlowExecutionStatusEnum AwaitingConfirmation = new("AWAITING_CONFIRMATION");

    public static readonly FlowExecutionStatusEnum Confirmed = new("CONFIRMED");

    public static readonly FlowExecutionStatusEnum Starting = new("STARTING");

    public static readonly FlowExecutionStatusEnum Running = new("RUNNING");

    public static readonly FlowExecutionStatusEnum Completed = new("COMPLETED");

    public static readonly FlowExecutionStatusEnum Canceled = new("CANCELED");

    public TResult Match<TResult>(Func<TResult> onProcessing,
        Func<TResult> onReady,
        Func<TResult> onAwaitingConfirmation,
        Func<TResult> onConfirmed,
        Func<TResult> onStarting,
        Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Processing => onProcessing(),
            _ when this == Ready => onReady(),
            _ when this == AwaitingConfirmation => onAwaitingConfirmation(),
            _ when this == Confirmed => onConfirmed(),
            _ when this == Starting => onStarting(),
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onProcessing,
        Action onReady,
        Action onAwaitingConfirmation,
        Action onConfirmed,
        Action onStarting,
        Action onRunning,
        Action onCompleted,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Processing) onProcessing();
        else if (this == Ready) onReady();
        else if (this == AwaitingConfirmation) onAwaitingConfirmation();
        else if (this == Confirmed) onConfirmed();
        else if (this == Starting) onStarting();
        else if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
