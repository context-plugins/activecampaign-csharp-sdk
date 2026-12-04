using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveAllListsError : ApiError
{
    private readonly Optional<Lists403ErrorModel> _lists403ErrorModelValue;

    private RetrieveAllListsError(Optional<Lists403ErrorModel> lists403ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _lists403ErrorModelValue = lists403ErrorModelValue;
    }

    private static RetrieveAllListsError AsLists403ErrorModel(Lists403ErrorModel value) =>
        new(Optional<Lists403ErrorModel>.Some(value), default);

    private static RetrieveAllListsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetLists403ErrorModel([NotNullWhen(true)] out Lists403ErrorModel? value) =>
        _lists403ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Lists403ErrorModel, TResult> onLists403ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetLists403ErrorModel(out var lists403ErrorModelValue) => onLists403ErrorModel(
                lists403ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveAllListsError)} holds no value.")
        };

    public void Match(Action<Lists403ErrorModel> onLists403ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetLists403ErrorModel(out var lists403ErrorModelValue)) onLists403ErrorModel(lists403ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveAllListsError)} holds no value.");
    }

    private static Task<RetrieveAllListsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<Lists403ErrorModel>().As(AsLists403ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveAllListsError> Response { get; } = new(Create);
}
