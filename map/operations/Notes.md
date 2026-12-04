<!-- Generated file — do not edit; regenerated with the SDK. -->

# Notes — operations

Accessor: `client.Notes` · Source: `src/Activecampaign/Api/Notes.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateANote

- **Auth**: `options.ApiToken`
- **Signature**: `CreateANote(CreateANoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `NotesResponseCreateANote`
- **Error**: `ApiException<CreateANoteError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateANoteRequest` | `src/Activecampaign/Requests/Notes/CreateANoteRequest.cs` |
| `NotesRequest` | `src/Activecampaign/Models/NotesRequest.cs` |
| `NotesResponseCreateANote` | `src/Activecampaign/Models/NotesResponseCreateANote.cs` |
| `CreateANoteError` | `src/Activecampaign/Errors/CreateANoteError.cs` |

### DeleteNote

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteNote(DeleteNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteNoteError>` — **Case A (typed)**
- **Error accessors**: `TryGetNotes403ErrorModel([NotNullWhen(true)] out Notes403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteNoteRequest` | `src/Activecampaign/Requests/Notes/DeleteNoteRequest.cs` |
| `DeleteNoteError` | `src/Activecampaign/Errors/DeleteNoteError.cs` |
| `Notes403ErrorModel` | `src/Activecampaign/Models/Notes403ErrorModel.cs` |

### RetrieveANote

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveANote(RetrieveANoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `NotesResponseRetrieveANote`
- **Error**: `ApiException<RetrieveANoteError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveANoteRequest` | `src/Activecampaign/Requests/Notes/RetrieveANoteRequest.cs` |
| `NotesResponseRetrieveANote` | `src/Activecampaign/Models/NotesResponseRetrieveANote.cs` |
| `RetrieveANoteError` | `src/Activecampaign/Errors/RetrieveANoteError.cs` |

### RetrieveListOfAllNotes

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveListOfAllNotes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `NotesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `NotesResponse` | `src/Activecampaign/Models/NotesResponse.cs` |

### UpdateANote

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateANote(UpdateANoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `NotesResponseUpdateANote`
- **Error**: `ApiException<UpdateANoteError>` — **Case A (typed)**
- **Error accessors**: `TryGetNotes403ErrorModel([NotNullWhen(true)] out Notes403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateANoteRequest` | `src/Activecampaign/Requests/Notes/UpdateANoteRequest.cs` |
| `NotesRequestUpdateANote` | `src/Activecampaign/Models/NotesRequestUpdateANote.cs` |
| `NotesResponseUpdateANote` | `src/Activecampaign/Models/NotesResponseUpdateANote.cs` |
| `UpdateANoteError` | `src/Activecampaign/Errors/UpdateANoteError.cs` |
| `Notes403ErrorModel` | `src/Activecampaign/Models/Notes403ErrorModel.cs` |

