using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateCampaignError : ApiError
{
    private readonly Optional<Campaign400ErrorCreateCampaign> _campaign400ErrorCreateCampaignValue;

    private CreateCampaignError(Optional<Campaign400ErrorCreateCampaign> campaign400ErrorCreateCampaignValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _campaign400ErrorCreateCampaignValue = campaign400ErrorCreateCampaignValue;
    }

    private static CreateCampaignError AsCampaign400ErrorCreateCampaign(Campaign400ErrorCreateCampaign value) =>
        new(Optional<Campaign400ErrorCreateCampaign>.Some(value), default);

    private static CreateCampaignError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetCampaign400ErrorCreateCampaign([NotNullWhen(true)] out Campaign400ErrorCreateCampaign? value) =>
        _campaign400ErrorCreateCampaignValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Campaign400ErrorCreateCampaign, TResult> onCampaign400ErrorCreateCampaign,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCampaign400ErrorCreateCampaign(
                out var campaign400ErrorCreateCampaignValue) => onCampaign400ErrorCreateCampaign(
                campaign400ErrorCreateCampaignValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateCampaignError)} holds no value.")
        };

    public void Match(Action<Campaign400ErrorCreateCampaign> onCampaign400ErrorCreateCampaign,
        Action<RawError> otherwise)
    {
        if (TryGetCampaign400ErrorCreateCampaign(
            out var campaign400ErrorCreateCampaignValue)) onCampaign400ErrorCreateCampaign(
            campaign400ErrorCreateCampaignValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateCampaignError)} holds no value.");
    }

    private static Task<CreateCampaignError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Campaign400ErrorCreateCampaign>().As(AsCampaign400ErrorCreateCampaign),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateCampaignError> Response { get; } = new(Create);
}
