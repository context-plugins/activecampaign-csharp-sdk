using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveATaskOutcomeError : ApiError
{
    private readonly Optional<TaskOutcomes404ErrorRetrieveATaskOutcome> _taskOutcomes404ErrorRetrieveATaskOutcomeValue;

    private RetrieveATaskOutcomeError(Optional<TaskOutcomes404ErrorRetrieveATaskOutcome> taskOutcomes404ErrorRetrieveATaskOutcomeValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _taskOutcomes404ErrorRetrieveATaskOutcomeValue = taskOutcomes404ErrorRetrieveATaskOutcomeValue;
    }

    private static RetrieveATaskOutcomeError AsTaskOutcomes404ErrorRetrieveATaskOutcome(TaskOutcomes404ErrorRetrieveATaskOutcome value) =>
        new(Optional<TaskOutcomes404ErrorRetrieveATaskOutcome>.Some(value), default);

    private static RetrieveATaskOutcomeError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetTaskOutcomes404ErrorRetrieveATaskOutcome([NotNullWhen(true)] out TaskOutcomes404ErrorRetrieveATaskOutcome? value) =>
        _taskOutcomes404ErrorRetrieveATaskOutcomeValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<TaskOutcomes404ErrorRetrieveATaskOutcome, TResult> onTaskOutcomes404ErrorRetrieveATaskOutcome,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTaskOutcomes404ErrorRetrieveATaskOutcome(
                out var taskOutcomes404ErrorRetrieveATaskOutcomeValue) => onTaskOutcomes404ErrorRetrieveATaskOutcome(
                taskOutcomes404ErrorRetrieveATaskOutcomeValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveATaskOutcomeError)} holds no value.")
        };

    public void Match(Action<TaskOutcomes404ErrorRetrieveATaskOutcome> onTaskOutcomes404ErrorRetrieveATaskOutcome,
        Action<RawError> otherwise)
    {
        if (TryGetTaskOutcomes404ErrorRetrieveATaskOutcome(
            out var taskOutcomes404ErrorRetrieveATaskOutcomeValue)) onTaskOutcomes404ErrorRetrieveATaskOutcome(
            taskOutcomes404ErrorRetrieveATaskOutcomeValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveATaskOutcomeError)} holds no value.");
    }

    private static Task<RetrieveATaskOutcomeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<TaskOutcomes404ErrorRetrieveATaskOutcome>().As(
                AsTaskOutcomes404ErrorRetrieveATaskOutcome),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveATaskOutcomeError> Response { get; } = new(Create);
}
