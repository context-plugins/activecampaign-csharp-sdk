using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveAnAssociationError : ApiError
{
    private readonly Optional<AccountContacts404ErrorModel> _accountContacts404ErrorModelValue;

    private RetrieveAnAssociationError(Optional<AccountContacts404ErrorModel> accountContacts404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accountContacts404ErrorModelValue = accountContacts404ErrorModelValue;
    }

    private static RetrieveAnAssociationError AsAccountContacts404ErrorModel(AccountContacts404ErrorModel value) =>
        new(Optional<AccountContacts404ErrorModel>.Some(value), default);

    private static RetrieveAnAssociationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetAccountContacts404ErrorModel([NotNullWhen(true)] out AccountContacts404ErrorModel? value) =>
        _accountContacts404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccountContacts404ErrorModel, TResult> onAccountContacts404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccountContacts404ErrorModel(
                out var accountContacts404ErrorModelValue) => onAccountContacts404ErrorModel(
                accountContacts404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveAnAssociationError)} holds no value.")
        };

    public void Match(Action<AccountContacts404ErrorModel> onAccountContacts404ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetAccountContacts404ErrorModel(
            out var accountContacts404ErrorModelValue)) onAccountContacts404ErrorModel(
            accountContacts404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveAnAssociationError)} holds no value.");
    }

    private static Task<RetrieveAnAssociationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<AccountContacts404ErrorModel>().As(AsAccountContacts404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveAnAssociationError> Response { get; } = new(Create);
}
