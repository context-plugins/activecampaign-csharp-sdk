using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveACustomFieldValueError : ApiError
{
    private readonly Optional<AccountCustomFieldData404ErrorModel> _accountCustomFieldData404ErrorModelValue;

    private RetrieveACustomFieldValueError(Optional<AccountCustomFieldData404ErrorModel> accountCustomFieldData404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accountCustomFieldData404ErrorModelValue = accountCustomFieldData404ErrorModelValue;
    }

    private static RetrieveACustomFieldValueError AsAccountCustomFieldData404ErrorModel(AccountCustomFieldData404ErrorModel value) =>
        new(Optional<AccountCustomFieldData404ErrorModel>.Some(value), default);

    private static RetrieveACustomFieldValueError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetAccountCustomFieldData404ErrorModel([NotNullWhen(true)] out AccountCustomFieldData404ErrorModel? value) =>
        _accountCustomFieldData404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccountCustomFieldData404ErrorModel, TResult> onAccountCustomFieldData404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccountCustomFieldData404ErrorModel(
                out var accountCustomFieldData404ErrorModelValue) => onAccountCustomFieldData404ErrorModel(
                accountCustomFieldData404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveACustomFieldValueError)} holds no value.")
        };

    public void Match(Action<AccountCustomFieldData404ErrorModel> onAccountCustomFieldData404ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccountCustomFieldData404ErrorModel(
            out var accountCustomFieldData404ErrorModelValue)) onAccountCustomFieldData404ErrorModel(
            accountCustomFieldData404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveACustomFieldValueError)} holds no value.");
    }

    private static Task<RetrieveACustomFieldValueError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<AccountCustomFieldData404ErrorModel>().As(AsAccountCustomFieldData404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveACustomFieldValueError> Response { get; } = new(Create);
}
