using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class SavedResponsesError : ApiError
{
    private readonly Optional<SavedResponses422ErrorSavedResponses> _savedResponses422ErrorSavedResponsesValue;

    private SavedResponsesError(Optional<SavedResponses422ErrorSavedResponses> savedResponses422ErrorSavedResponsesValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _savedResponses422ErrorSavedResponsesValue = savedResponses422ErrorSavedResponsesValue;
    }

    private static SavedResponsesError AsSavedResponses422ErrorSavedResponses(SavedResponses422ErrorSavedResponses value) =>
        new(Optional<SavedResponses422ErrorSavedResponses>.Some(value), default);

    private static SavedResponsesError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetSavedResponses422ErrorSavedResponses([NotNullWhen(true)] out SavedResponses422ErrorSavedResponses? value) =>
        _savedResponses422ErrorSavedResponsesValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<SavedResponses422ErrorSavedResponses, TResult> onSavedResponses422ErrorSavedResponses,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSavedResponses422ErrorSavedResponses(
                out var savedResponses422ErrorSavedResponsesValue) => onSavedResponses422ErrorSavedResponses(
                savedResponses422ErrorSavedResponsesValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SavedResponsesError)} holds no value.")
        };

    public void Match(Action<SavedResponses422ErrorSavedResponses> onSavedResponses422ErrorSavedResponses,
        Action<RawError> otherwise)
    {
        if (TryGetSavedResponses422ErrorSavedResponses(
            out var savedResponses422ErrorSavedResponsesValue)) onSavedResponses422ErrorSavedResponses(
            savedResponses422ErrorSavedResponsesValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SavedResponsesError)} holds no value.");
    }

    private static Task<SavedResponsesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<SavedResponses422ErrorSavedResponses>().As(AsSavedResponses422ErrorSavedResponses),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SavedResponsesError> Response { get; } = new(Create);
}
