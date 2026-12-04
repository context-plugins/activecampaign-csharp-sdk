using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveASavedresponseError : ApiError
{
    private readonly Optional<SavedResponses404ErrorRetrieveASavedresponse> _savedResponses404ErrorRetrieveASavedresponseValue;

    private RetrieveASavedresponseError(Optional<SavedResponses404ErrorRetrieveASavedresponse> savedResponses404ErrorRetrieveASavedresponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _savedResponses404ErrorRetrieveASavedresponseValue = savedResponses404ErrorRetrieveASavedresponseValue;
    }

    private static RetrieveASavedresponseError AsSavedResponses404ErrorRetrieveASavedresponse(SavedResponses404ErrorRetrieveASavedresponse value) =>
        new(Optional<SavedResponses404ErrorRetrieveASavedresponse>.Some(value), default);

    private static RetrieveASavedresponseError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetSavedResponses404ErrorRetrieveASavedresponse([NotNullWhen(true)] out SavedResponses404ErrorRetrieveASavedresponse? value) =>
        _savedResponses404ErrorRetrieveASavedresponseValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<SavedResponses404ErrorRetrieveASavedresponse, TResult> onSavedResponses404ErrorRetrieveASavedresponse,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSavedResponses404ErrorRetrieveASavedresponse(
                out var savedResponses404ErrorRetrieveASavedresponseValue) => onSavedResponses404ErrorRetrieveASavedresponse(
                savedResponses404ErrorRetrieveASavedresponseValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveASavedresponseError)} holds no value.")
        };

    public void Match(Action<SavedResponses404ErrorRetrieveASavedresponse> onSavedResponses404ErrorRetrieveASavedresponse,
        Action<RawError> otherwise)
    {
        if (TryGetSavedResponses404ErrorRetrieveASavedresponse(
            out var savedResponses404ErrorRetrieveASavedresponseValue)) onSavedResponses404ErrorRetrieveASavedresponse(
            savedResponses404ErrorRetrieveASavedresponseValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveASavedresponseError)} holds no value.");
    }

    private static Task<RetrieveASavedresponseError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<SavedResponses404ErrorRetrieveASavedresponse>().As(
                AsSavedResponses404ErrorRetrieveASavedresponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveASavedresponseError> Response { get; } = new(Create);
}
