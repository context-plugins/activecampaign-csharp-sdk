using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveATaskTypeOutcomeRelationError : ApiError
{
    private readonly Optional<TasktypeOutcomeRels404ErrorModel> _tasktypeOutcomeRels404ErrorModelValue;

    private RetrieveATaskTypeOutcomeRelationError(Optional<TasktypeOutcomeRels404ErrorModel> tasktypeOutcomeRels404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _tasktypeOutcomeRels404ErrorModelValue = tasktypeOutcomeRels404ErrorModelValue;
    }

    private static RetrieveATaskTypeOutcomeRelationError AsTasktypeOutcomeRels404ErrorModel(TasktypeOutcomeRels404ErrorModel value) =>
        new(Optional<TasktypeOutcomeRels404ErrorModel>.Some(value), default);

    private static RetrieveATaskTypeOutcomeRelationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetTasktypeOutcomeRels404ErrorModel([NotNullWhen(true)] out TasktypeOutcomeRels404ErrorModel? value) =>
        _tasktypeOutcomeRels404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<TasktypeOutcomeRels404ErrorModel, TResult> onTasktypeOutcomeRels404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTasktypeOutcomeRels404ErrorModel(
                out var tasktypeOutcomeRels404ErrorModelValue) => onTasktypeOutcomeRels404ErrorModel(
                tasktypeOutcomeRels404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveATaskTypeOutcomeRelationError)} holds no value.")
        };

    public void Match(Action<TasktypeOutcomeRels404ErrorModel> onTasktypeOutcomeRels404ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetTasktypeOutcomeRels404ErrorModel(
            out var tasktypeOutcomeRels404ErrorModelValue)) onTasktypeOutcomeRels404ErrorModel(
            tasktypeOutcomeRels404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveATaskTypeOutcomeRelationError)} holds no value.");
    }

    private static Task<RetrieveATaskTypeOutcomeRelationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<TasktypeOutcomeRels404ErrorModel>().As(AsTasktypeOutcomeRels404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveATaskTypeOutcomeRelationError> Response { get; } = new(Create);
}
