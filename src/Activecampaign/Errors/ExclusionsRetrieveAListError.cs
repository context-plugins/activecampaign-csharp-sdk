using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class ExclusionsRetrieveAListError : ApiError
{
    private readonly Optional<ListsExclusions422ErrorModel> _listsExclusions422ErrorModelValue;

    private ExclusionsRetrieveAListError(Optional<ListsExclusions422ErrorModel> listsExclusions422ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _listsExclusions422ErrorModelValue = listsExclusions422ErrorModelValue;
    }

    private static ExclusionsRetrieveAListError AsListsExclusions422ErrorModel(ListsExclusions422ErrorModel value) =>
        new(Optional<ListsExclusions422ErrorModel>.Some(value), default);

    private static ExclusionsRetrieveAListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetListsExclusions422ErrorModel([NotNullWhen(true)] out ListsExclusions422ErrorModel? value) =>
        _listsExclusions422ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ListsExclusions422ErrorModel, TResult> onListsExclusions422ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListsExclusions422ErrorModel(
                out var listsExclusions422ErrorModelValue) => onListsExclusions422ErrorModel(
                listsExclusions422ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ExclusionsRetrieveAListError)} holds no value.")
        };

    public void Match(Action<ListsExclusions422ErrorModel> onListsExclusions422ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetListsExclusions422ErrorModel(
            out var listsExclusions422ErrorModelValue)) onListsExclusions422ErrorModel(
            listsExclusions422ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ExclusionsRetrieveAListError)} holds no value.");
    }

    private static Task<ExclusionsRetrieveAListError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<ListsExclusions422ErrorModel>().As(AsListsExclusions422ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ExclusionsRetrieveAListError> Response { get; } = new(Create);
}
