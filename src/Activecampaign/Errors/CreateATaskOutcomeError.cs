using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateATaskOutcomeError : ApiError
{
    private readonly Optional<TaskOutcomes422ErrorCreateATaskOutcome> _taskOutcomes422ErrorCreateATaskOutcomeValue;

    private CreateATaskOutcomeError(Optional<TaskOutcomes422ErrorCreateATaskOutcome> taskOutcomes422ErrorCreateATaskOutcomeValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _taskOutcomes422ErrorCreateATaskOutcomeValue = taskOutcomes422ErrorCreateATaskOutcomeValue;
    }

    private static CreateATaskOutcomeError AsTaskOutcomes422ErrorCreateATaskOutcome(TaskOutcomes422ErrorCreateATaskOutcome value) =>
        new(Optional<TaskOutcomes422ErrorCreateATaskOutcome>.Some(value), default);

    private static CreateATaskOutcomeError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetTaskOutcomes422ErrorCreateATaskOutcome([NotNullWhen(true)] out TaskOutcomes422ErrorCreateATaskOutcome? value) =>
        _taskOutcomes422ErrorCreateATaskOutcomeValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<TaskOutcomes422ErrorCreateATaskOutcome, TResult> onTaskOutcomes422ErrorCreateATaskOutcome,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTaskOutcomes422ErrorCreateATaskOutcome(
                out var taskOutcomes422ErrorCreateATaskOutcomeValue) => onTaskOutcomes422ErrorCreateATaskOutcome(
                taskOutcomes422ErrorCreateATaskOutcomeValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateATaskOutcomeError)} holds no value.")
        };

    public void Match(Action<TaskOutcomes422ErrorCreateATaskOutcome> onTaskOutcomes422ErrorCreateATaskOutcome,
        Action<RawError> otherwise)
    {
        if (TryGetTaskOutcomes422ErrorCreateATaskOutcome(
            out var taskOutcomes422ErrorCreateATaskOutcomeValue)) onTaskOutcomes422ErrorCreateATaskOutcome(
            taskOutcomes422ErrorCreateATaskOutcomeValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateATaskOutcomeError)} holds no value.");
    }

    private static Task<CreateATaskOutcomeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<TaskOutcomes422ErrorCreateATaskOutcome>().As(AsTaskOutcomes422ErrorCreateATaskOutcome),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateATaskOutcomeError> Response { get; } = new(Create);
}
