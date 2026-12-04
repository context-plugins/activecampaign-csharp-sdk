using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateAnAccount1Error : ApiError
{
    private readonly Optional<AccountContacts422ErrorCreateAnAccount1> _accountContacts422ErrorCreateAnAccount1Value;

    private CreateAnAccount1Error(Optional<AccountContacts422ErrorCreateAnAccount1> accountContacts422ErrorCreateAnAccount1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _accountContacts422ErrorCreateAnAccount1Value = accountContacts422ErrorCreateAnAccount1Value;
    }

    private static CreateAnAccount1Error AsAccountContacts422ErrorCreateAnAccount1(AccountContacts422ErrorCreateAnAccount1 value) =>
        new(Optional<AccountContacts422ErrorCreateAnAccount1>.Some(value), default);

    private static CreateAnAccount1Error AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetAccountContacts422ErrorCreateAnAccount1([NotNullWhen(true)] out AccountContacts422ErrorCreateAnAccount1? value) =>
        _accountContacts422ErrorCreateAnAccount1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccountContacts422ErrorCreateAnAccount1, TResult> onAccountContacts422ErrorCreateAnAccount1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccountContacts422ErrorCreateAnAccount1(
                out var accountContacts422ErrorCreateAnAccount1Value) => onAccountContacts422ErrorCreateAnAccount1(
                accountContacts422ErrorCreateAnAccount1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateAnAccount1Error)} holds no value.")
        };

    public void Match(Action<AccountContacts422ErrorCreateAnAccount1> onAccountContacts422ErrorCreateAnAccount1,
        Action<RawError> otherwise)
    {
        if (TryGetAccountContacts422ErrorCreateAnAccount1(
            out var accountContacts422ErrorCreateAnAccount1Value)) onAccountContacts422ErrorCreateAnAccount1(
            accountContacts422ErrorCreateAnAccount1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateAnAccount1Error)} holds no value.");
    }

    private static Task<CreateAnAccount1Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<AccountContacts422ErrorCreateAnAccount1>().As(
                AsAccountContacts422ErrorCreateAnAccount1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateAnAccount1Error> Response { get; } = new(Create);
}
