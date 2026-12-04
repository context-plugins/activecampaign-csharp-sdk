using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveVariableError : ApiError
{
    private readonly Optional<Personalizations404ErrorModel> _personalizations404ErrorModelValue;

    private RetrieveVariableError(Optional<Personalizations404ErrorModel> personalizations404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _personalizations404ErrorModelValue = personalizations404ErrorModelValue;
    }

    private static RetrieveVariableError AsPersonalizations404ErrorModel(Personalizations404ErrorModel value) =>
        new(Optional<Personalizations404ErrorModel>.Some(value), default);

    private static RetrieveVariableError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetPersonalizations404ErrorModel([NotNullWhen(true)] out Personalizations404ErrorModel? value) =>
        _personalizations404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Personalizations404ErrorModel, TResult> onPersonalizations404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPersonalizations404ErrorModel(
                out var personalizations404ErrorModelValue) => onPersonalizations404ErrorModel(
                personalizations404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveVariableError)} holds no value.")
        };

    public void Match(Action<Personalizations404ErrorModel> onPersonalizations404ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetPersonalizations404ErrorModel(
            out var personalizations404ErrorModelValue)) onPersonalizations404ErrorModel(
            personalizations404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveVariableError)} holds no value.");
    }

    private static Task<RetrieveVariableError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Personalizations404ErrorModel>().As(AsPersonalizations404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveVariableError> Response { get; } = new(Create);
}
