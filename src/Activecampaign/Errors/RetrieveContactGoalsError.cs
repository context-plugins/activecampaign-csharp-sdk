using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactGoalsError : ApiError
{
    private readonly Optional<ContactsContactGoals404ErrorRetrieveContactGoals> _contactsContactGoals404ErrorRetrieveContactGoalsValue;

    private RetrieveContactGoalsError(Optional<ContactsContactGoals404ErrorRetrieveContactGoals> contactsContactGoals404ErrorRetrieveContactGoalsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsContactGoals404ErrorRetrieveContactGoalsValue = contactsContactGoals404ErrorRetrieveContactGoalsValue;
    }

    private static RetrieveContactGoalsError AsContactsContactGoals404ErrorRetrieveContactGoals(ContactsContactGoals404ErrorRetrieveContactGoals value) =>
        new(Optional<ContactsContactGoals404ErrorRetrieveContactGoals>.Some(value), default);

    private static RetrieveContactGoalsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsContactGoals404ErrorRetrieveContactGoals([NotNullWhen(true)] out ContactsContactGoals404ErrorRetrieveContactGoals? value) =>
        _contactsContactGoals404ErrorRetrieveContactGoalsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsContactGoals404ErrorRetrieveContactGoals, TResult> onContactsContactGoals404ErrorRetrieveContactGoals,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsContactGoals404ErrorRetrieveContactGoals(
                out var contactsContactGoals404ErrorRetrieveContactGoalsValue) => onContactsContactGoals404ErrorRetrieveContactGoals(
                contactsContactGoals404ErrorRetrieveContactGoalsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactGoalsError)} holds no value.")
        };

    public void Match(Action<ContactsContactGoals404ErrorRetrieveContactGoals> onContactsContactGoals404ErrorRetrieveContactGoals,
        Action<RawError> otherwise)
    {
        if (TryGetContactsContactGoals404ErrorRetrieveContactGoals(
            out var contactsContactGoals404ErrorRetrieveContactGoalsValue)) onContactsContactGoals404ErrorRetrieveContactGoals(
            contactsContactGoals404ErrorRetrieveContactGoalsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactGoalsError)} holds no value.");
    }

    private static Task<RetrieveContactGoalsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsContactGoals404ErrorRetrieveContactGoals>().As(
                AsContactsContactGoals404ErrorRetrieveContactGoals),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactGoalsError> Response { get; } = new(Create);
}
