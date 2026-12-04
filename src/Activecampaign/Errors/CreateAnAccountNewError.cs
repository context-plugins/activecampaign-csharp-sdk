using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateAnAccountNewError : ApiError
{
    private readonly Optional<Accounts422ErrorCreateAnAccountNew> _accounts422ErrorCreateAnAccountNewValue;

    private CreateAnAccountNewError(Optional<Accounts422ErrorCreateAnAccountNew> accounts422ErrorCreateAnAccountNewValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accounts422ErrorCreateAnAccountNewValue = accounts422ErrorCreateAnAccountNewValue;
    }

    private static CreateAnAccountNewError AsAccounts422ErrorCreateAnAccountNew(Accounts422ErrorCreateAnAccountNew value) =>
        new(Optional<Accounts422ErrorCreateAnAccountNew>.Some(value), default);

    private static CreateAnAccountNewError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetAccounts422ErrorCreateAnAccountNew([NotNullWhen(true)] out Accounts422ErrorCreateAnAccountNew? value) =>
        _accounts422ErrorCreateAnAccountNewValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Accounts422ErrorCreateAnAccountNew, TResult> onAccounts422ErrorCreateAnAccountNew,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccounts422ErrorCreateAnAccountNew(
                out var accounts422ErrorCreateAnAccountNewValue) => onAccounts422ErrorCreateAnAccountNew(
                accounts422ErrorCreateAnAccountNewValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateAnAccountNewError)} holds no value.")
        };

    public void Match(Action<Accounts422ErrorCreateAnAccountNew> onAccounts422ErrorCreateAnAccountNew,
        Action<RawError> otherwise)
    {
        if (TryGetAccounts422ErrorCreateAnAccountNew(
            out var accounts422ErrorCreateAnAccountNewValue)) onAccounts422ErrorCreateAnAccountNew(
            accounts422ErrorCreateAnAccountNewValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateAnAccountNewError)} holds no value.");
    }

    private static Task<CreateAnAccountNewError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<Accounts422ErrorCreateAnAccountNew>().As(AsAccounts422ErrorCreateAnAccountNew),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateAnAccountNewError> Response { get; } = new(Create);
}
