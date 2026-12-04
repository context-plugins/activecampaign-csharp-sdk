using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteAContactautomationError : ApiError
{
    private readonly Optional<ContactAutomations403ErrorModel> _contactAutomations403ErrorModelValue;

    private DeleteAContactautomationError(Optional<ContactAutomations403ErrorModel> contactAutomations403ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactAutomations403ErrorModelValue = contactAutomations403ErrorModelValue;
    }

    private static DeleteAContactautomationError AsContactAutomations403ErrorModel(ContactAutomations403ErrorModel value) =>
        new(Optional<ContactAutomations403ErrorModel>.Some(value), default);

    private static DeleteAContactautomationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactAutomations403ErrorModel([NotNullWhen(true)] out ContactAutomations403ErrorModel? value) =>
        _contactAutomations403ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactAutomations403ErrorModel, TResult> onContactAutomations403ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactAutomations403ErrorModel(
                out var contactAutomations403ErrorModelValue) => onContactAutomations403ErrorModel(
                contactAutomations403ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteAContactautomationError)} holds no value.")
        };

    public void Match(Action<ContactAutomations403ErrorModel> onContactAutomations403ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetContactAutomations403ErrorModel(
            out var contactAutomations403ErrorModelValue)) onContactAutomations403ErrorModel(
            contactAutomations403ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteAContactautomationError)} holds no value.");
    }

    private static Task<DeleteAContactautomationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<ContactAutomations403ErrorModel>().As(AsContactAutomations403ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteAContactautomationError> Response { get; } = new(Create);
}
