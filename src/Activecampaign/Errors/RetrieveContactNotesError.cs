using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactNotesError : ApiError
{
    private readonly Optional<ContactsNotes404ErrorRetrieveContactNotes> _contactsNotes404ErrorRetrieveContactNotesValue;

    private RetrieveContactNotesError(Optional<ContactsNotes404ErrorRetrieveContactNotes> contactsNotes404ErrorRetrieveContactNotesValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsNotes404ErrorRetrieveContactNotesValue = contactsNotes404ErrorRetrieveContactNotesValue;
    }

    private static RetrieveContactNotesError AsContactsNotes404ErrorRetrieveContactNotes(ContactsNotes404ErrorRetrieveContactNotes value) =>
        new(Optional<ContactsNotes404ErrorRetrieveContactNotes>.Some(value), default);

    private static RetrieveContactNotesError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsNotes404ErrorRetrieveContactNotes([NotNullWhen(true)] out ContactsNotes404ErrorRetrieveContactNotes? value) =>
        _contactsNotes404ErrorRetrieveContactNotesValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsNotes404ErrorRetrieveContactNotes, TResult> onContactsNotes404ErrorRetrieveContactNotes,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsNotes404ErrorRetrieveContactNotes(
                out var contactsNotes404ErrorRetrieveContactNotesValue) => onContactsNotes404ErrorRetrieveContactNotes(
                contactsNotes404ErrorRetrieveContactNotesValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactNotesError)} holds no value.")
        };

    public void Match(Action<ContactsNotes404ErrorRetrieveContactNotes> onContactsNotes404ErrorRetrieveContactNotes,
        Action<RawError> otherwise)
    {
        if (TryGetContactsNotes404ErrorRetrieveContactNotes(
            out var contactsNotes404ErrorRetrieveContactNotesValue)) onContactsNotes404ErrorRetrieveContactNotes(
            contactsNotes404ErrorRetrieveContactNotesValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactNotesError)} holds no value.");
    }

    private static Task<RetrieveContactNotesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsNotes404ErrorRetrieveContactNotes>().As(
                AsContactsNotes404ErrorRetrieveContactNotes),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactNotesError> Response { get; } = new(Create);
}
