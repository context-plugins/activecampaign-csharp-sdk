using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveAContactautomationError : ApiError
{
    private readonly Optional<ContactAutomations404ErrorRetrieveAContactautomation> _contactAutomations404ErrorRetrieveAContactautomationValue;

    private RetrieveAContactautomationError(Optional<ContactAutomations404ErrorRetrieveAContactautomation> contactAutomations404ErrorRetrieveAContactautomationValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactAutomations404ErrorRetrieveAContactautomationValue =
            contactAutomations404ErrorRetrieveAContactautomationValue;
    }

    private static RetrieveAContactautomationError AsContactAutomations404ErrorRetrieveAContactautomation(ContactAutomations404ErrorRetrieveAContactautomation value) =>
        new(Optional<ContactAutomations404ErrorRetrieveAContactautomation>.Some(value), default);

    private static RetrieveAContactautomationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactAutomations404ErrorRetrieveAContactautomation([NotNullWhen(true)] out ContactAutomations404ErrorRetrieveAContactautomation? value) =>
        _contactAutomations404ErrorRetrieveAContactautomationValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactAutomations404ErrorRetrieveAContactautomation, TResult> onContactAutomations404ErrorRetrieveAContactautomation,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactAutomations404ErrorRetrieveAContactautomation(
                out var contactAutomations404ErrorRetrieveAContactautomationValue) => onContactAutomations404ErrorRetrieveAContactautomation(
                contactAutomations404ErrorRetrieveAContactautomationValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveAContactautomationError)} holds no value.")
        };

    public void Match(Action<ContactAutomations404ErrorRetrieveAContactautomation> onContactAutomations404ErrorRetrieveAContactautomation,
        Action<RawError> otherwise)
    {
        if (TryGetContactAutomations404ErrorRetrieveAContactautomation(
            out var contactAutomations404ErrorRetrieveAContactautomationValue)) onContactAutomations404ErrorRetrieveAContactautomation(
            contactAutomations404ErrorRetrieveAContactautomationValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveAContactautomationError)} holds no value.");
    }

    private static Task<RetrieveAContactautomationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactAutomations404ErrorRetrieveAContactautomation>().As(
                AsContactAutomations404ErrorRetrieveAContactautomation),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveAContactautomationError> Response { get; } = new(Create);
}
