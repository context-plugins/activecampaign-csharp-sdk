<!-- Generated file — do not edit; regenerated with the SDK. -->

# Calendars — operations

Accessor: `client.Calendars` · Source: `src/Activecampaign/Api/Calendars.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateACalendarFeed

- **Auth**: `options.ApiToken`
- **Signature**: `CreateACalendarFeed(CreateACalendarFeedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CalendarsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateACalendarFeedRequest` | `src/Activecampaign/Requests/Calendars/CreateACalendarFeedRequest.cs` |
| `CalendarsRequest` | `src/Activecampaign/Models/CalendarsRequest.cs` |
| `CalendarsResponse` | `src/Activecampaign/Models/CalendarsResponse.cs` |

### ListAllCalendarFeeds

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllCalendarFeeds(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CalendarsResponseListAllCalendarFeeds`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CalendarsResponseListAllCalendarFeeds` | `src/Activecampaign/Models/CalendarsResponseListAllCalendarFeeds.cs` |

### ListAllCalendarFeeds1

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllCalendarFeeds1(ListAllCalendarFeeds1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CalendarsResponseListAllCalendarFeeds1`
- **Error**: `ApiException<ListAllCalendarFeeds1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetCalendars404ErrorListAllCalendarFeeds1([NotNullWhen(true)] out Calendars404ErrorListAllCalendarFeeds1? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllCalendarFeeds1Request` | `src/Activecampaign/Requests/Calendars/ListAllCalendarFeeds1Request.cs` |
| `CalendarsResponseListAllCalendarFeeds1` | `src/Activecampaign/Models/CalendarsResponseListAllCalendarFeeds1.cs` |
| `ListAllCalendarFeeds1Error` | `src/Activecampaign/Errors/ListAllCalendarFeeds1Error.cs` |
| `Calendars404ErrorListAllCalendarFeeds1` | `src/Activecampaign/Models/Calendars404ErrorListAllCalendarFeeds1.cs` |

### RemoveACalendarFeed

- **Auth**: `options.ApiToken`
- **Signature**: `RemoveACalendarFeed(RemoveACalendarFeedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RemoveACalendarFeedRequest` | `src/Activecampaign/Requests/Calendars/RemoveACalendarFeedRequest.cs` |

### UpdateACalendarFeed

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateACalendarFeed(UpdateACalendarFeedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CalendarsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateACalendarFeedRequest` | `src/Activecampaign/Requests/Calendars/UpdateACalendarFeedRequest.cs` |
| `CalendarsRequestUpdateACalendarFeed` | `src/Activecampaign/Models/CalendarsRequestUpdateACalendarFeed.cs` |
| `CalendarsResponse` | `src/Activecampaign/Models/CalendarsResponse.cs` |

