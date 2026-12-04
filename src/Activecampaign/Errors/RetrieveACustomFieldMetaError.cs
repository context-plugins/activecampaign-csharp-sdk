using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveACustomFieldMetaError : ApiError
{
    private readonly Optional<AccountCustomFieldMeta404ErrorModel> _accountCustomFieldMeta404ErrorModelValue;

    private RetrieveACustomFieldMetaError(Optional<AccountCustomFieldMeta404ErrorModel> accountCustomFieldMeta404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accountCustomFieldMeta404ErrorModelValue = accountCustomFieldMeta404ErrorModelValue;
    }

    private static RetrieveACustomFieldMetaError AsAccountCustomFieldMeta404ErrorModel(AccountCustomFieldMeta404ErrorModel value) =>
        new(Optional<AccountCustomFieldMeta404ErrorModel>.Some(value), default);

    private static RetrieveACustomFieldMetaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetAccountCustomFieldMeta404ErrorModel([NotNullWhen(true)] out AccountCustomFieldMeta404ErrorModel? value) =>
        _accountCustomFieldMeta404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccountCustomFieldMeta404ErrorModel, TResult> onAccountCustomFieldMeta404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccountCustomFieldMeta404ErrorModel(
                out var accountCustomFieldMeta404ErrorModelValue) => onAccountCustomFieldMeta404ErrorModel(
                accountCustomFieldMeta404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveACustomFieldMetaError)} holds no value.")
        };

    public void Match(Action<AccountCustomFieldMeta404ErrorModel> onAccountCustomFieldMeta404ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccountCustomFieldMeta404ErrorModel(
            out var accountCustomFieldMeta404ErrorModelValue)) onAccountCustomFieldMeta404ErrorModel(
            accountCustomFieldMeta404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveACustomFieldMetaError)} holds no value.");
    }

    private static Task<RetrieveACustomFieldMetaError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<AccountCustomFieldMeta404ErrorModel>().As(AsAccountCustomFieldMeta404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveACustomFieldMetaError> Response { get; } = new(Create);
}
