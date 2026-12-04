using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveAMessageError : ApiError
{
    private readonly Optional<Messages404ErrorModel> _messages404ErrorModelValue;

    private RetrieveAMessageError(Optional<Messages404ErrorModel> messages404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _messages404ErrorModelValue = messages404ErrorModelValue;
    }

    private static RetrieveAMessageError AsMessages404ErrorModel(Messages404ErrorModel value) =>
        new(Optional<Messages404ErrorModel>.Some(value), default);

    private static RetrieveAMessageError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetMessages404ErrorModel([NotNullWhen(true)] out Messages404ErrorModel? value) =>
        _messages404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Messages404ErrorModel, TResult> onMessages404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetMessages404ErrorModel(out var messages404ErrorModelValue) => onMessages404ErrorModel(
                messages404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveAMessageError)} holds no value.")
        };

    public void Match(Action<Messages404ErrorModel> onMessages404ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetMessages404ErrorModel(out var messages404ErrorModelValue)) onMessages404ErrorModel(
            messages404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveAMessageError)} holds no value.");
    }

    private static Task<RetrieveAMessageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Messages404ErrorModel>().As(AsMessages404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveAMessageError> Response { get; } = new(Create);
}
