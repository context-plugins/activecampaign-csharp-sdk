using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class UpdateACustomDealFieldValueError : ApiError
{
    private readonly Optional<DealCustomFieldData404ErrorModel> _dealCustomFieldData404ErrorModelValue;

    private readonly Optional<DealCustomFieldData422ErrorUpdateACustomDealFieldValue> _dealCustomFieldData422ErrorUpdateACustomDealFieldValueValue;

    private UpdateACustomDealFieldValueError(Optional<DealCustomFieldData404ErrorModel> dealCustomFieldData404ErrorModelValue,
        Optional<DealCustomFieldData422ErrorUpdateACustomDealFieldValue> dealCustomFieldData422ErrorUpdateACustomDealFieldValueValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dealCustomFieldData404ErrorModelValue = dealCustomFieldData404ErrorModelValue;
        _dealCustomFieldData422ErrorUpdateACustomDealFieldValueValue =
            dealCustomFieldData422ErrorUpdateACustomDealFieldValueValue;
    }

    private static UpdateACustomDealFieldValueError AsDealCustomFieldData404ErrorModel(DealCustomFieldData404ErrorModel value) =>
        new(Optional<DealCustomFieldData404ErrorModel>.Some(value), default, default);

    private static UpdateACustomDealFieldValueError AsDealCustomFieldData422ErrorUpdateACustomDealFieldValue(DealCustomFieldData422ErrorUpdateACustomDealFieldValue value) =>
        new(default, Optional<DealCustomFieldData422ErrorUpdateACustomDealFieldValue>.Some(value), default);

    private static UpdateACustomDealFieldValueError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetDealCustomFieldData404ErrorModel([NotNullWhen(true)] out DealCustomFieldData404ErrorModel? value) =>
        _dealCustomFieldData404ErrorModelValue.TryGetValue(out value);

    public bool TryGetDealCustomFieldData422ErrorUpdateACustomDealFieldValue([NotNullWhen(true)] out DealCustomFieldData422ErrorUpdateACustomDealFieldValue? value) =>
        _dealCustomFieldData422ErrorUpdateACustomDealFieldValueValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DealCustomFieldData404ErrorModel, TResult> onDealCustomFieldData404ErrorModel,
        Func<DealCustomFieldData422ErrorUpdateACustomDealFieldValue, TResult> onDealCustomFieldData422ErrorUpdateACustomDealFieldValue,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDealCustomFieldData404ErrorModel(
                out var dealCustomFieldData404ErrorModelValue) => onDealCustomFieldData404ErrorModel(
                dealCustomFieldData404ErrorModelValue),
            _ when TryGetDealCustomFieldData422ErrorUpdateACustomDealFieldValue(
                out var dealCustomFieldData422ErrorUpdateACustomDealFieldValueValue) => onDealCustomFieldData422ErrorUpdateACustomDealFieldValue(
                dealCustomFieldData422ErrorUpdateACustomDealFieldValueValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateACustomDealFieldValueError)} holds no value.")
        };

    public void Match(Action<DealCustomFieldData404ErrorModel> onDealCustomFieldData404ErrorModel,
        Action<DealCustomFieldData422ErrorUpdateACustomDealFieldValue> onDealCustomFieldData422ErrorUpdateACustomDealFieldValue,
        Action<RawError> otherwise)
    {
        if (TryGetDealCustomFieldData404ErrorModel(
            out var dealCustomFieldData404ErrorModelValue)) onDealCustomFieldData404ErrorModel(
            dealCustomFieldData404ErrorModelValue);
        else if (TryGetDealCustomFieldData422ErrorUpdateACustomDealFieldValue(
            out var dealCustomFieldData422ErrorUpdateACustomDealFieldValueValue)) onDealCustomFieldData422ErrorUpdateACustomDealFieldValue(
            dealCustomFieldData422ErrorUpdateACustomDealFieldValueValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateACustomDealFieldValueError)} holds no value.");
    }

    private static Task<UpdateACustomDealFieldValueError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<DealCustomFieldData404ErrorModel>().As(AsDealCustomFieldData404ErrorModel),
            422 => response.Json<DealCustomFieldData422ErrorUpdateACustomDealFieldValue>().As(
                AsDealCustomFieldData422ErrorUpdateACustomDealFieldValue),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateACustomDealFieldValueError> Response { get; } = new(Create);
}
