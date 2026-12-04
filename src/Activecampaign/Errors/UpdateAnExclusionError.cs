using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class UpdateAnExclusionError : ApiError
{
    private readonly Optional<ListsExclusions403ErrorUpdateAnExclusion> _listsExclusions403ErrorUpdateAnExclusionValue;

    private readonly Optional<ListsExclusions404ErrorModel> _listsExclusions404ErrorModelValue;

    private readonly Optional<ListsExclusions422ErrorModel> _listsExclusions422ErrorModelValue;

    private UpdateAnExclusionError(Optional<ListsExclusions403ErrorUpdateAnExclusion> listsExclusions403ErrorUpdateAnExclusionValue,
        Optional<ListsExclusions404ErrorModel> listsExclusions404ErrorModelValue,
        Optional<ListsExclusions422ErrorModel> listsExclusions422ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _listsExclusions403ErrorUpdateAnExclusionValue = listsExclusions403ErrorUpdateAnExclusionValue;
        _listsExclusions404ErrorModelValue = listsExclusions404ErrorModelValue;
        _listsExclusions422ErrorModelValue = listsExclusions422ErrorModelValue;
    }

    private static UpdateAnExclusionError AsListsExclusions403ErrorUpdateAnExclusion(ListsExclusions403ErrorUpdateAnExclusion value) =>
        new(Optional<ListsExclusions403ErrorUpdateAnExclusion>.Some(value), default, default, default);

    private static UpdateAnExclusionError AsListsExclusions404ErrorModel(ListsExclusions404ErrorModel value) =>
        new(default, Optional<ListsExclusions404ErrorModel>.Some(value), default, default);

    private static UpdateAnExclusionError AsListsExclusions422ErrorModel(ListsExclusions422ErrorModel value) =>
        new(default, default, Optional<ListsExclusions422ErrorModel>.Some(value), default);

    private static UpdateAnExclusionError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetListsExclusions403ErrorUpdateAnExclusion([NotNullWhen(true)] out ListsExclusions403ErrorUpdateAnExclusion? value) =>
        _listsExclusions403ErrorUpdateAnExclusionValue.TryGetValue(out value);

    public bool TryGetListsExclusions404ErrorModel([NotNullWhen(true)] out ListsExclusions404ErrorModel? value) =>
        _listsExclusions404ErrorModelValue.TryGetValue(out value);

    public bool TryGetListsExclusions422ErrorModel([NotNullWhen(true)] out ListsExclusions422ErrorModel? value) =>
        _listsExclusions422ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ListsExclusions403ErrorUpdateAnExclusion, TResult> onListsExclusions403ErrorUpdateAnExclusion,
        Func<ListsExclusions404ErrorModel, TResult> onListsExclusions404ErrorModel,
        Func<ListsExclusions422ErrorModel, TResult> onListsExclusions422ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListsExclusions403ErrorUpdateAnExclusion(
                out var listsExclusions403ErrorUpdateAnExclusionValue) => onListsExclusions403ErrorUpdateAnExclusion(
                listsExclusions403ErrorUpdateAnExclusionValue),
            _ when TryGetListsExclusions404ErrorModel(
                out var listsExclusions404ErrorModelValue) => onListsExclusions404ErrorModel(
                listsExclusions404ErrorModelValue),
            _ when TryGetListsExclusions422ErrorModel(
                out var listsExclusions422ErrorModelValue) => onListsExclusions422ErrorModel(
                listsExclusions422ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateAnExclusionError)} holds no value.")
        };

    public void Match(Action<ListsExclusions403ErrorUpdateAnExclusion> onListsExclusions403ErrorUpdateAnExclusion,
        Action<ListsExclusions404ErrorModel> onListsExclusions404ErrorModel,
        Action<ListsExclusions422ErrorModel> onListsExclusions422ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetListsExclusions403ErrorUpdateAnExclusion(
            out var listsExclusions403ErrorUpdateAnExclusionValue)) onListsExclusions403ErrorUpdateAnExclusion(
            listsExclusions403ErrorUpdateAnExclusionValue);
        else if (TryGetListsExclusions404ErrorModel(
            out var listsExclusions404ErrorModelValue)) onListsExclusions404ErrorModel(
            listsExclusions404ErrorModelValue);
        else if (TryGetListsExclusions422ErrorModel(
            out var listsExclusions422ErrorModelValue)) onListsExclusions422ErrorModel(
            listsExclusions422ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateAnExclusionError)} holds no value.");
    }

    private static Task<UpdateAnExclusionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<ListsExclusions403ErrorUpdateAnExclusion>().As(
                AsListsExclusions403ErrorUpdateAnExclusion),
            404 => response.Json<ListsExclusions404ErrorModel>().As(AsListsExclusions404ErrorModel),
            422 => response.Json<ListsExclusions422ErrorModel>().As(AsListsExclusions422ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateAnExclusionError> Response { get; } = new(Create);
}
