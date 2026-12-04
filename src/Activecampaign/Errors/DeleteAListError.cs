using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteAListError : ApiError
{
    private readonly Optional<Lists403ErrorDeleteAListModel> _lists403ErrorDeleteAListModelValue;

    private DeleteAListError(Optional<Lists403ErrorDeleteAListModel> lists403ErrorDeleteAListModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _lists403ErrorDeleteAListModelValue = lists403ErrorDeleteAListModelValue;
    }

    private static DeleteAListError AsLists403ErrorDeleteAListModel(Lists403ErrorDeleteAListModel value) =>
        new(Optional<Lists403ErrorDeleteAListModel>.Some(value), default);

    private static DeleteAListError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetLists403ErrorDeleteAListModel([NotNullWhen(true)] out Lists403ErrorDeleteAListModel? value) =>
        _lists403ErrorDeleteAListModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Lists403ErrorDeleteAListModel, TResult> onLists403ErrorDeleteAListModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetLists403ErrorDeleteAListModel(
                out var lists403ErrorDeleteAListModelValue) => onLists403ErrorDeleteAListModel(
                lists403ErrorDeleteAListModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteAListError)} holds no value.")
        };

    public void Match(Action<Lists403ErrorDeleteAListModel> onLists403ErrorDeleteAListModel, Action<RawError> otherwise)
    {
        if (TryGetLists403ErrorDeleteAListModel(
            out var lists403ErrorDeleteAListModelValue)) onLists403ErrorDeleteAListModel(
            lists403ErrorDeleteAListModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteAListError)} holds no value.");
    }

    private static Task<DeleteAListError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<Lists403ErrorDeleteAListModel>().As(AsLists403ErrorDeleteAListModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteAListError> Response { get; } = new(Create);
}
