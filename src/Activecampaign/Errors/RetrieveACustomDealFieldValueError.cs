using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveACustomDealFieldValueError : ApiError
{
    private readonly Optional<DealCustomFieldData404ErrorModel> _dealCustomFieldData404ErrorModelValue;

    private RetrieveACustomDealFieldValueError(Optional<DealCustomFieldData404ErrorModel> dealCustomFieldData404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dealCustomFieldData404ErrorModelValue = dealCustomFieldData404ErrorModelValue;
    }

    private static RetrieveACustomDealFieldValueError AsDealCustomFieldData404ErrorModel(DealCustomFieldData404ErrorModel value) =>
        new(Optional<DealCustomFieldData404ErrorModel>.Some(value), default);

    private static RetrieveACustomDealFieldValueError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetDealCustomFieldData404ErrorModel([NotNullWhen(true)] out DealCustomFieldData404ErrorModel? value) =>
        _dealCustomFieldData404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DealCustomFieldData404ErrorModel, TResult> onDealCustomFieldData404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDealCustomFieldData404ErrorModel(
                out var dealCustomFieldData404ErrorModelValue) => onDealCustomFieldData404ErrorModel(
                dealCustomFieldData404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveACustomDealFieldValueError)} holds no value.")
        };

    public void Match(Action<DealCustomFieldData404ErrorModel> onDealCustomFieldData404ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetDealCustomFieldData404ErrorModel(
            out var dealCustomFieldData404ErrorModelValue)) onDealCustomFieldData404ErrorModel(
            dealCustomFieldData404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveACustomDealFieldValueError)} holds no value.");
    }

    private static Task<RetrieveACustomDealFieldValueError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<DealCustomFieldData404ErrorModel>().As(AsDealCustomFieldData404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveACustomDealFieldValueError> Response { get; } = new(Create);
}
