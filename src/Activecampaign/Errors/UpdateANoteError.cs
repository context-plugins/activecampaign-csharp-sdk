using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class UpdateANoteError : ApiError
{
    private readonly Optional<Notes403ErrorModel> _notes403ErrorModelValue;

    private UpdateANoteError(Optional<Notes403ErrorModel> notes403ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _notes403ErrorModelValue = notes403ErrorModelValue;
    }

    private static UpdateANoteError AsNotes403ErrorModel(Notes403ErrorModel value) =>
        new(Optional<Notes403ErrorModel>.Some(value), default);

    private static UpdateANoteError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNotes403ErrorModel([NotNullWhen(true)] out Notes403ErrorModel? value) =>
        _notes403ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Notes403ErrorModel, TResult> onNotes403ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNotes403ErrorModel(out var notes403ErrorModelValue) => onNotes403ErrorModel(
                notes403ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateANoteError)} holds no value.")
        };

    public void Match(Action<Notes403ErrorModel> onNotes403ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetNotes403ErrorModel(out var notes403ErrorModelValue)) onNotes403ErrorModel(notes403ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateANoteError)} holds no value.");
    }

    private static Task<UpdateANoteError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<Notes403ErrorModel>().As(AsNotes403ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateANoteError> Response { get; } = new(Create);
}
