using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class LocalEventsError : ApiError
{
    private readonly Optional<Localevent403ErrorLocalEvents> _localevent403ErrorLocalEventsValue;

    private LocalEventsError(Optional<Localevent403ErrorLocalEvents> localevent403ErrorLocalEventsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _localevent403ErrorLocalEventsValue = localevent403ErrorLocalEventsValue;
    }

    private static LocalEventsError AsLocalevent403ErrorLocalEvents(Localevent403ErrorLocalEvents value) =>
        new(Optional<Localevent403ErrorLocalEvents>.Some(value), default);

    private static LocalEventsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetLocalevent403ErrorLocalEvents([NotNullWhen(true)] out Localevent403ErrorLocalEvents? value) =>
        _localevent403ErrorLocalEventsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Localevent403ErrorLocalEvents, TResult> onLocalevent403ErrorLocalEvents,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetLocalevent403ErrorLocalEvents(
                out var localevent403ErrorLocalEventsValue) => onLocalevent403ErrorLocalEvents(
                localevent403ErrorLocalEventsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(LocalEventsError)} holds no value.")
        };

    public void Match(Action<Localevent403ErrorLocalEvents> onLocalevent403ErrorLocalEvents, Action<RawError> otherwise)
    {
        if (TryGetLocalevent403ErrorLocalEvents(
            out var localevent403ErrorLocalEventsValue)) onLocalevent403ErrorLocalEvents(
            localevent403ErrorLocalEventsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(LocalEventsError)} holds no value.");
    }

    private static Task<LocalEventsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<Localevent403ErrorLocalEvents>().As(AsLocalevent403ErrorLocalEvents),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<LocalEventsError> Response { get; } = new(Create);
}
