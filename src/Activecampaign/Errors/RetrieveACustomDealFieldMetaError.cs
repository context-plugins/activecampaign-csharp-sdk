using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveACustomDealFieldMetaError : ApiError
{
    private readonly Optional<DealCustomFieldMeta404ErrorModel> _dealCustomFieldMeta404ErrorModelValue;

    private RetrieveACustomDealFieldMetaError(Optional<DealCustomFieldMeta404ErrorModel> dealCustomFieldMeta404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dealCustomFieldMeta404ErrorModelValue = dealCustomFieldMeta404ErrorModelValue;
    }

    private static RetrieveACustomDealFieldMetaError AsDealCustomFieldMeta404ErrorModel(DealCustomFieldMeta404ErrorModel value) =>
        new(Optional<DealCustomFieldMeta404ErrorModel>.Some(value), default);

    private static RetrieveACustomDealFieldMetaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetDealCustomFieldMeta404ErrorModel([NotNullWhen(true)] out DealCustomFieldMeta404ErrorModel? value) =>
        _dealCustomFieldMeta404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DealCustomFieldMeta404ErrorModel, TResult> onDealCustomFieldMeta404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDealCustomFieldMeta404ErrorModel(
                out var dealCustomFieldMeta404ErrorModelValue) => onDealCustomFieldMeta404ErrorModel(
                dealCustomFieldMeta404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveACustomDealFieldMetaError)} holds no value.")
        };

    public void Match(Action<DealCustomFieldMeta404ErrorModel> onDealCustomFieldMeta404ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetDealCustomFieldMeta404ErrorModel(
            out var dealCustomFieldMeta404ErrorModelValue)) onDealCustomFieldMeta404ErrorModel(
            dealCustomFieldMeta404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveACustomDealFieldMetaError)} holds no value.");
    }

    private static Task<RetrieveACustomDealFieldMetaError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<DealCustomFieldMeta404ErrorModel>().As(AsDealCustomFieldMeta404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveACustomDealFieldMetaError> Response { get; } = new(Create);
}
