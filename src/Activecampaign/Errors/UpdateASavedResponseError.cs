using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class UpdateASavedResponseError : ApiError
{
    private readonly Optional<SavedResponses422ErrorUpdateASavedResponseModel> _savedResponses422ErrorUpdateASavedResponseModelValue;

    private UpdateASavedResponseError(Optional<SavedResponses422ErrorUpdateASavedResponseModel> savedResponses422ErrorUpdateASavedResponseModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _savedResponses422ErrorUpdateASavedResponseModelValue = savedResponses422ErrorUpdateASavedResponseModelValue;
    }

    private static UpdateASavedResponseError AsSavedResponses422ErrorUpdateASavedResponseModel(SavedResponses422ErrorUpdateASavedResponseModel value) =>
        new(Optional<SavedResponses422ErrorUpdateASavedResponseModel>.Some(value), default);

    private static UpdateASavedResponseError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetSavedResponses422ErrorUpdateASavedResponseModel([NotNullWhen(true)] out SavedResponses422ErrorUpdateASavedResponseModel? value) =>
        _savedResponses422ErrorUpdateASavedResponseModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<SavedResponses422ErrorUpdateASavedResponseModel, TResult> onSavedResponses422ErrorUpdateASavedResponseModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSavedResponses422ErrorUpdateASavedResponseModel(
                out var savedResponses422ErrorUpdateASavedResponseModelValue) => onSavedResponses422ErrorUpdateASavedResponseModel(
                savedResponses422ErrorUpdateASavedResponseModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateASavedResponseError)} holds no value.")
        };

    public void Match(Action<SavedResponses422ErrorUpdateASavedResponseModel> onSavedResponses422ErrorUpdateASavedResponseModel,
        Action<RawError> otherwise)
    {
        if (TryGetSavedResponses422ErrorUpdateASavedResponseModel(
            out var savedResponses422ErrorUpdateASavedResponseModelValue)) onSavedResponses422ErrorUpdateASavedResponseModel(
            savedResponses422ErrorUpdateASavedResponseModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateASavedResponseError)} holds no value.");
    }

    private static Task<UpdateASavedResponseError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<SavedResponses422ErrorUpdateASavedResponseModel>().As(
                AsSavedResponses422ErrorUpdateASavedResponseModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateASavedResponseError> Response { get; } = new(Create);
}
