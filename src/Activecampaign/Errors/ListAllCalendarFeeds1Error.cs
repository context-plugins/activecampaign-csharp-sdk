using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class ListAllCalendarFeeds1Error : ApiError
{
    private readonly Optional<Calendars404ErrorListAllCalendarFeeds1> _calendars404ErrorListAllCalendarFeeds1Value;

    private ListAllCalendarFeeds1Error(Optional<Calendars404ErrorListAllCalendarFeeds1> calendars404ErrorListAllCalendarFeeds1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _calendars404ErrorListAllCalendarFeeds1Value = calendars404ErrorListAllCalendarFeeds1Value;
    }

    private static ListAllCalendarFeeds1Error AsCalendars404ErrorListAllCalendarFeeds1(Calendars404ErrorListAllCalendarFeeds1 value) =>
        new(Optional<Calendars404ErrorListAllCalendarFeeds1>.Some(value), default);

    private static ListAllCalendarFeeds1Error AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetCalendars404ErrorListAllCalendarFeeds1([NotNullWhen(true)] out Calendars404ErrorListAllCalendarFeeds1? value) =>
        _calendars404ErrorListAllCalendarFeeds1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<Calendars404ErrorListAllCalendarFeeds1, TResult> onCalendars404ErrorListAllCalendarFeeds1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCalendars404ErrorListAllCalendarFeeds1(
                out var calendars404ErrorListAllCalendarFeeds1Value) => onCalendars404ErrorListAllCalendarFeeds1(
                calendars404ErrorListAllCalendarFeeds1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListAllCalendarFeeds1Error)} holds no value.")
        };

    public void Match(Action<Calendars404ErrorListAllCalendarFeeds1> onCalendars404ErrorListAllCalendarFeeds1,
        Action<RawError> otherwise)
    {
        if (TryGetCalendars404ErrorListAllCalendarFeeds1(
            out var calendars404ErrorListAllCalendarFeeds1Value)) onCalendars404ErrorListAllCalendarFeeds1(
            calendars404ErrorListAllCalendarFeeds1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListAllCalendarFeeds1Error)} holds no value.");
    }

    private static Task<ListAllCalendarFeeds1Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Calendars404ErrorListAllCalendarFeeds1>().As(AsCalendars404ErrorListAllCalendarFeeds1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListAllCalendarFeeds1Error> Response { get; } = new(Create);
}
