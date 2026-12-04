using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveAListError : ApiError
{
    private readonly Optional<Lists403ErrorModel> _lists403ErrorModelValue;

    private readonly Optional<Lists404ErrorRetrieveAList> _lists404ErrorRetrieveAListValue;

    private RetrieveAListError(Optional<Lists403ErrorModel> lists403ErrorModelValue,
        Optional<Lists404ErrorRetrieveAList> lists404ErrorRetrieveAListValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _lists403ErrorModelValue = lists403ErrorModelValue;
        _lists404ErrorRetrieveAListValue = lists404ErrorRetrieveAListValue;
    }

    private static RetrieveAListError AsLists403ErrorModel(Lists403ErrorModel value) =>
        new(Optional<Lists403ErrorModel>.Some(value), default, default);

    private static RetrieveAListError AsLists404ErrorRetrieveAList(Lists404ErrorRetrieveAList value) =>
        new(default, Optional<Lists404ErrorRetrieveAList>.Some(value), default);

    private static RetrieveAListError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetLists403ErrorModel([NotNullWhen(true)] out Lists403ErrorModel? value) =>
        _lists403ErrorModelValue.TryGetValue(out value);

    public bool TryGetLists404ErrorRetrieveAList([NotNullWhen(true)] out Lists404ErrorRetrieveAList? value) =>
        _lists404ErrorRetrieveAListValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Lists403ErrorModel, TResult> onLists403ErrorModel,
        Func<Lists404ErrorRetrieveAList, TResult> onLists404ErrorRetrieveAList,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetLists403ErrorModel(out var lists403ErrorModelValue) => onLists403ErrorModel(
                lists403ErrorModelValue),
            _ when TryGetLists404ErrorRetrieveAList(
                out var lists404ErrorRetrieveAListValue) => onLists404ErrorRetrieveAList(
                lists404ErrorRetrieveAListValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveAListError)} holds no value.")
        };

    public void Match(Action<Lists403ErrorModel> onLists403ErrorModel,
        Action<Lists404ErrorRetrieveAList> onLists404ErrorRetrieveAList,
        Action<RawError> otherwise)
    {
        if (TryGetLists403ErrorModel(out var lists403ErrorModelValue)) onLists403ErrorModel(lists403ErrorModelValue);
        else if (TryGetLists404ErrorRetrieveAList(
            out var lists404ErrorRetrieveAListValue)) onLists404ErrorRetrieveAList(lists404ErrorRetrieveAListValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveAListError)} holds no value.");
    }

    private static Task<RetrieveAListError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<Lists403ErrorModel>().As(AsLists403ErrorModel),
            404 => response.Json<Lists404ErrorRetrieveAList>().As(AsLists404ErrorRetrieveAList),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveAListError> Response { get; } = new(Create);
}
