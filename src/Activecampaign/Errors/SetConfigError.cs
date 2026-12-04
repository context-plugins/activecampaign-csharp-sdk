using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class SetConfigError : ApiError
{
    private readonly Optional<Configs404ErrorSetConfig> _configs404ErrorSetConfigValue;

    private SetConfigError(Optional<Configs404ErrorSetConfig> configs404ErrorSetConfigValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _configs404ErrorSetConfigValue = configs404ErrorSetConfigValue;
    }

    private static SetConfigError AsConfigs404ErrorSetConfig(Configs404ErrorSetConfig value) =>
        new(Optional<Configs404ErrorSetConfig>.Some(value), default);

    private static SetConfigError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetConfigs404ErrorSetConfig([NotNullWhen(true)] out Configs404ErrorSetConfig? value) =>
        _configs404ErrorSetConfigValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Configs404ErrorSetConfig, TResult> onConfigs404ErrorSetConfig,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConfigs404ErrorSetConfig(out var configs404ErrorSetConfigValue) => onConfigs404ErrorSetConfig(
                configs404ErrorSetConfigValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SetConfigError)} holds no value.")
        };

    public void Match(Action<Configs404ErrorSetConfig> onConfigs404ErrorSetConfig, Action<RawError> otherwise)
    {
        if (TryGetConfigs404ErrorSetConfig(out var configs404ErrorSetConfigValue)) onConfigs404ErrorSetConfig(
            configs404ErrorSetConfigValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SetConfigError)} holds no value.");
    }

    private static Task<SetConfigError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Configs404ErrorSetConfig>().As(AsConfigs404ErrorSetConfig),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SetConfigError> Response { get; } = new(Create);
}
