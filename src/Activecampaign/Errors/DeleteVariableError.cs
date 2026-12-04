using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteVariableError : ApiError
{
    private readonly Optional<Personalizations400ErrorDeleteVariable> _personalizations400ErrorDeleteVariableValue;

    private DeleteVariableError(Optional<Personalizations400ErrorDeleteVariable> personalizations400ErrorDeleteVariableValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _personalizations400ErrorDeleteVariableValue = personalizations400ErrorDeleteVariableValue;
    }

    private static DeleteVariableError AsPersonalizations400ErrorDeleteVariable(Personalizations400ErrorDeleteVariable value) =>
        new(Optional<Personalizations400ErrorDeleteVariable>.Some(value), default);

    private static DeleteVariableError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetPersonalizations400ErrorDeleteVariable([NotNullWhen(true)] out Personalizations400ErrorDeleteVariable? value) =>
        _personalizations400ErrorDeleteVariableValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Personalizations400ErrorDeleteVariable, TResult> onPersonalizations400ErrorDeleteVariable,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPersonalizations400ErrorDeleteVariable(
                out var personalizations400ErrorDeleteVariableValue) => onPersonalizations400ErrorDeleteVariable(
                personalizations400ErrorDeleteVariableValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteVariableError)} holds no value.")
        };

    public void Match(Action<Personalizations400ErrorDeleteVariable> onPersonalizations400ErrorDeleteVariable,
        Action<RawError> otherwise)
    {
        if (TryGetPersonalizations400ErrorDeleteVariable(
            out var personalizations400ErrorDeleteVariableValue)) onPersonalizations400ErrorDeleteVariable(
            personalizations400ErrorDeleteVariableValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteVariableError)} holds no value.");
    }

    private static Task<DeleteVariableError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Personalizations400ErrorDeleteVariable>().As(AsPersonalizations400ErrorDeleteVariable),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteVariableError> Response { get; } = new(Create);
}
