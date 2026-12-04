using System;
using System.Text.Json;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveLinksAssociatedCampaignError : ApiError
{
    private readonly Optional<JsonElement> _jsonElementValue;

    private RetrieveLinksAssociatedCampaignError(Optional<JsonElement> jsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _jsonElementValue = jsonElementValue;
    }

    private static RetrieveLinksAssociatedCampaignError AsJsonElement(JsonElement value) =>
        new(Optional<JsonElement>.Some(value), default);

    private static RetrieveLinksAssociatedCampaignError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<JsonElement, TResult> onJsonElement, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveLinksAssociatedCampaignError)} holds no value.")
        };

    public void Match(Action<JsonElement> onJsonElement, Action<RawError> otherwise)
    {
        if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveLinksAssociatedCampaignError)} holds no value.");
    }

    private static Task<RetrieveLinksAssociatedCampaignError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveLinksAssociatedCampaignError> Response { get; } = new(Create);
}
