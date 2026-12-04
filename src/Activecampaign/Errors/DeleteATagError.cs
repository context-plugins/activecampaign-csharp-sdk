using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteATagError : ApiError
{
    private readonly Optional<Tags404ErrorModel> _tags404ErrorModelValue;

    private DeleteATagError(Optional<Tags404ErrorModel> tags404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _tags404ErrorModelValue = tags404ErrorModelValue;
    }

    private static DeleteATagError AsTags404ErrorModel(Tags404ErrorModel value) =>
        new(Optional<Tags404ErrorModel>.Some(value), default);

    private static DeleteATagError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetTags404ErrorModel([NotNullWhen(true)] out Tags404ErrorModel? value) =>
        _tags404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Tags404ErrorModel, TResult> onTags404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTags404ErrorModel(out var tags404ErrorModelValue) => onTags404ErrorModel(
                tags404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteATagError)} holds no value.")
        };

    public void Match(Action<Tags404ErrorModel> onTags404ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetTags404ErrorModel(out var tags404ErrorModelValue)) onTags404ErrorModel(tags404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteATagError)} holds no value.");
    }

    private static Task<DeleteATagError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Tags404ErrorModel>().As(AsTags404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteATagError> Response { get; } = new(Create);
}
