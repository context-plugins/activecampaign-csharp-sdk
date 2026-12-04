using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class ExclusionsRetrieveAnExclusionError : ApiError
{
    private readonly Optional<ListsExclusions404ErrorModel> _listsExclusions404ErrorModelValue;

    private ExclusionsRetrieveAnExclusionError(Optional<ListsExclusions404ErrorModel> listsExclusions404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _listsExclusions404ErrorModelValue = listsExclusions404ErrorModelValue;
    }

    private static ExclusionsRetrieveAnExclusionError AsListsExclusions404ErrorModel(ListsExclusions404ErrorModel value) =>
        new(Optional<ListsExclusions404ErrorModel>.Some(value), default);

    private static ExclusionsRetrieveAnExclusionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetListsExclusions404ErrorModel([NotNullWhen(true)] out ListsExclusions404ErrorModel? value) =>
        _listsExclusions404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ListsExclusions404ErrorModel, TResult> onListsExclusions404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListsExclusions404ErrorModel(
                out var listsExclusions404ErrorModelValue) => onListsExclusions404ErrorModel(
                listsExclusions404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ExclusionsRetrieveAnExclusionError)} holds no value.")
        };

    public void Match(Action<ListsExclusions404ErrorModel> onListsExclusions404ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetListsExclusions404ErrorModel(
            out var listsExclusions404ErrorModelValue)) onListsExclusions404ErrorModel(
            listsExclusions404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ExclusionsRetrieveAnExclusionError)} holds no value.");
    }

    private static Task<ExclusionsRetrieveAnExclusionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ListsExclusions404ErrorModel>().As(AsListsExclusions404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ExclusionsRetrieveAnExclusionError> Response { get; } = new(Create);
}
