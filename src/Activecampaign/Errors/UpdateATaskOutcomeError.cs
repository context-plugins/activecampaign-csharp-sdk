using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class UpdateATaskOutcomeError : ApiError
{
    private readonly Optional<TaskOutccomes422ErrorUpdateATaskOutcome> _taskOutccomes422ErrorUpdateATaskOutcomeValue;

    private UpdateATaskOutcomeError(Optional<TaskOutccomes422ErrorUpdateATaskOutcome> taskOutccomes422ErrorUpdateATaskOutcomeValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _taskOutccomes422ErrorUpdateATaskOutcomeValue = taskOutccomes422ErrorUpdateATaskOutcomeValue;
    }

    private static UpdateATaskOutcomeError AsTaskOutccomes422ErrorUpdateATaskOutcome(TaskOutccomes422ErrorUpdateATaskOutcome value) =>
        new(Optional<TaskOutccomes422ErrorUpdateATaskOutcome>.Some(value), default);

    private static UpdateATaskOutcomeError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetTaskOutccomes422ErrorUpdateATaskOutcome([NotNullWhen(true)] out TaskOutccomes422ErrorUpdateATaskOutcome? value) =>
        _taskOutccomes422ErrorUpdateATaskOutcomeValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<TaskOutccomes422ErrorUpdateATaskOutcome, TResult> onTaskOutccomes422ErrorUpdateATaskOutcome,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTaskOutccomes422ErrorUpdateATaskOutcome(
                out var taskOutccomes422ErrorUpdateATaskOutcomeValue) => onTaskOutccomes422ErrorUpdateATaskOutcome(
                taskOutccomes422ErrorUpdateATaskOutcomeValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateATaskOutcomeError)} holds no value.")
        };

    public void Match(Action<TaskOutccomes422ErrorUpdateATaskOutcome> onTaskOutccomes422ErrorUpdateATaskOutcome,
        Action<RawError> otherwise)
    {
        if (TryGetTaskOutccomes422ErrorUpdateATaskOutcome(
            out var taskOutccomes422ErrorUpdateATaskOutcomeValue)) onTaskOutccomes422ErrorUpdateATaskOutcome(
            taskOutccomes422ErrorUpdateATaskOutcomeValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateATaskOutcomeError)} holds no value.");
    }

    private static Task<UpdateATaskOutcomeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<TaskOutccomes422ErrorUpdateATaskOutcome>().As(
                AsTaskOutccomes422ErrorUpdateATaskOutcome),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateATaskOutcomeError> Response { get; } = new(Create);
}
