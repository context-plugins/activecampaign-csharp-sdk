using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class StripoConfigError : ApiError
{
    private readonly Optional<StripoConfig422ErrorStripoConfig> _stripoConfig422ErrorStripoConfigValue;

    private StripoConfigError(Optional<StripoConfig422ErrorStripoConfig> stripoConfig422ErrorStripoConfigValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _stripoConfig422ErrorStripoConfigValue = stripoConfig422ErrorStripoConfigValue;
    }

    private static StripoConfigError AsStripoConfig422ErrorStripoConfig(StripoConfig422ErrorStripoConfig value) =>
        new(Optional<StripoConfig422ErrorStripoConfig>.Some(value), default);

    private static StripoConfigError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetStripoConfig422ErrorStripoConfig([NotNullWhen(true)] out StripoConfig422ErrorStripoConfig? value) =>
        _stripoConfig422ErrorStripoConfigValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<StripoConfig422ErrorStripoConfig, TResult> onStripoConfig422ErrorStripoConfig,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetStripoConfig422ErrorStripoConfig(
                out var stripoConfig422ErrorStripoConfigValue) => onStripoConfig422ErrorStripoConfig(
                stripoConfig422ErrorStripoConfigValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(StripoConfigError)} holds no value.")
        };

    public void Match(Action<StripoConfig422ErrorStripoConfig> onStripoConfig422ErrorStripoConfig,
        Action<RawError> otherwise)
    {
        if (TryGetStripoConfig422ErrorStripoConfig(
            out var stripoConfig422ErrorStripoConfigValue)) onStripoConfig422ErrorStripoConfig(
            stripoConfig422ErrorStripoConfigValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(StripoConfigError)} holds no value.");
    }

    private static Task<StripoConfigError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<StripoConfig422ErrorStripoConfig>().As(AsStripoConfig422ErrorStripoConfig),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<StripoConfigError> Response { get; } = new(Create);
}
