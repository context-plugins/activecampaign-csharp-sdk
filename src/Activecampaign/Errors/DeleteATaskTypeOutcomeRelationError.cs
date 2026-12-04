using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteATaskTypeOutcomeRelationError : ApiError
{
    private readonly Optional<TasktypeOutcomeRels404ErrorModel> _tasktypeOutcomeRels404ErrorModelValue;

    private DeleteATaskTypeOutcomeRelationError(Optional<TasktypeOutcomeRels404ErrorModel> tasktypeOutcomeRels404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _tasktypeOutcomeRels404ErrorModelValue = tasktypeOutcomeRels404ErrorModelValue;
    }

    private static DeleteATaskTypeOutcomeRelationError AsTasktypeOutcomeRels404ErrorModel(TasktypeOutcomeRels404ErrorModel value) =>
        new(Optional<TasktypeOutcomeRels404ErrorModel>.Some(value), default);

    private static DeleteATaskTypeOutcomeRelationError AsFallback(RawError value) =>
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
            _ => throw new InvalidOperationException($"{nameof(DeleteATaskTypeOutcomeRelationError)} holds no value.")
        };

    public void Match(Action<TasktypeOutcomeRels404ErrorModel> onTasktypeOutcomeRels404ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetTasktypeOutcomeRels404ErrorModel(
            out var tasktypeOutcomeRels404ErrorModelValue)) onTasktypeOutcomeRels404ErrorModel(
            tasktypeOutcomeRels404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteATaskTypeOutcomeRelationError)} holds no value.");
    }

    private static Task<DeleteATaskTypeOutcomeRelationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<TasktypeOutcomeRels404ErrorModel>().As(AsTasktypeOutcomeRels404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteATaskTypeOutcomeRelationError> Response { get; } = new(Create);
}
