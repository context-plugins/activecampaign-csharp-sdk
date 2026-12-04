using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveAFieldvaluesError : ApiError
{
    private readonly Optional<FieldValues403ErrorModel> _fieldValues403ErrorModelValue;

    private RetrieveAFieldvaluesError(Optional<FieldValues403ErrorModel> fieldValues403ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _fieldValues403ErrorModelValue = fieldValues403ErrorModelValue;
    }

    private static RetrieveAFieldvaluesError AsFieldValues403ErrorModel(FieldValues403ErrorModel value) =>
        new(Optional<FieldValues403ErrorModel>.Some(value), default);

    private static RetrieveAFieldvaluesError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetFieldValues403ErrorModel([NotNullWhen(true)] out FieldValues403ErrorModel? value) =>
        _fieldValues403ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<FieldValues403ErrorModel, TResult> onFieldValues403ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFieldValues403ErrorModel(out var fieldValues403ErrorModelValue) => onFieldValues403ErrorModel(
                fieldValues403ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveAFieldvaluesError)} holds no value.")
        };

    public void Match(Action<FieldValues403ErrorModel> onFieldValues403ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetFieldValues403ErrorModel(out var fieldValues403ErrorModelValue)) onFieldValues403ErrorModel(
            fieldValues403ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveAFieldvaluesError)} holds no value.");
    }

    private static Task<RetrieveAFieldvaluesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<FieldValues403ErrorModel>().As(AsFieldValues403ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveAFieldvaluesError> Response { get; } = new(Create);
}
