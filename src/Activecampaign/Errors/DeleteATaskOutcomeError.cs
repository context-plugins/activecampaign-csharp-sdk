using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteATaskOutcomeError : ApiError
{
    private readonly Optional<TaskOutccomes404ErrorDeleteATaskOutcome> _taskOutccomes404ErrorDeleteATaskOutcomeValue;

    private DeleteATaskOutcomeError(Optional<TaskOutccomes404ErrorDeleteATaskOutcome> taskOutccomes404ErrorDeleteATaskOutcomeValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _taskOutccomes404ErrorDeleteATaskOutcomeValue = taskOutccomes404ErrorDeleteATaskOutcomeValue;
    }

    private static DeleteATaskOutcomeError AsTaskOutccomes404ErrorDeleteATaskOutcome(TaskOutccomes404ErrorDeleteATaskOutcome value) =>
        new(Optional<TaskOutccomes404ErrorDeleteATaskOutcome>.Some(value), default);

    private static DeleteATaskOutcomeError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetTaskOutccomes404ErrorDeleteATaskOutcome([NotNullWhen(true)] out TaskOutccomes404ErrorDeleteATaskOutcome? value) =>
        _taskOutccomes404ErrorDeleteATaskOutcomeValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<TaskOutccomes404ErrorDeleteATaskOutcome, TResult> onTaskOutccomes404ErrorDeleteATaskOutcome,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTaskOutccomes404ErrorDeleteATaskOutcome(
                out var taskOutccomes404ErrorDeleteATaskOutcomeValue) => onTaskOutccomes404ErrorDeleteATaskOutcome(
                taskOutccomes404ErrorDeleteATaskOutcomeValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteATaskOutcomeError)} holds no value.")
        };

    public void Match(Action<TaskOutccomes404ErrorDeleteATaskOutcome> onTaskOutccomes404ErrorDeleteATaskOutcome,
        Action<RawError> otherwise)
    {
        if (TryGetTaskOutccomes404ErrorDeleteATaskOutcome(
            out var taskOutccomes404ErrorDeleteATaskOutcomeValue)) onTaskOutccomes404ErrorDeleteATaskOutcome(
            taskOutccomes404ErrorDeleteATaskOutcomeValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteATaskOutcomeError)} holds no value.");
    }

    private static Task<DeleteATaskOutcomeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<TaskOutccomes404ErrorDeleteATaskOutcome>().As(
                AsTaskOutccomes404ErrorDeleteATaskOutcome),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteATaskOutcomeError> Response { get; } = new(Create);
}
