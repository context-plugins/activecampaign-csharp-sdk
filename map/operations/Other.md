<!-- Generated file — do not edit; regenerated with the SDK. -->

# Other — operations

Accessor: `client.Other` · Source: `src/Activecampaign/Api/Other.cs` · 18 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddDomainToWhitelist

- **Auth**: `options.ApiToken`
- **Signature**: `AddDomainToWhitelist(AddDomainToWhitelistRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<AddDomainToWhitelistError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetJsonElement(out JsonElement value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddDomainToWhitelistRequest` | `src/Activecampaign/Requests/Other/AddDomainToWhitelistRequest.cs` |
| `PrismUrlWhitelistingsRequest` | `src/Activecampaign/Models/PrismUrlWhitelistingsRequest.cs` |
| `AddDomainToWhitelistError` | `src/Activecampaign/Errors/AddDomainToWhitelistError.cs` |

### CreateConnection

- **Auth**: `options.ApiToken`
- **Signature**: `CreateConnection(CreateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ConnectionsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateConnectionRequest` | `src/Activecampaign/Requests/Other/CreateConnectionRequest.cs` |
| `ConnectionsRequest` | `src/Activecampaign/Models/ConnectionsRequest.cs` |
| `ConnectionsResponse` | `src/Activecampaign/Models/ConnectionsResponse.cs` |

### DeleteConnection

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteConnection(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectionRequest` | `src/Activecampaign/Requests/Other/DeleteConnectionRequest.cs` |
| `DeleteConnectionError` | `src/Activecampaign/Errors/DeleteConnectionError.cs` |

### GetASingleRecordUsingExternalId

- **Auth**: `options.ApiToken`
- **Signature**: `GetASingleRecordUsingExternalId(GetASingleRecordUsingExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SchemdId`, `ExternalId`
- **Returns**: `RecordsExternalResponse`
- **Error**: `ApiException<GetASingleRecordUsingExternalIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetRecordsExternal400ErrorGetASingleRecordUsingExternalId([NotNullWhen(true)] out RecordsExternal400ErrorGetASingleRecordUsingExternalId? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetASingleRecordUsingExternalIdRequest` | `src/Activecampaign/Requests/Other/GetASingleRecordUsingExternalIdRequest.cs` |
| `RecordsExternalResponse` | `src/Activecampaign/Models/RecordsExternalResponse.cs` |
| `GetASingleRecordUsingExternalIdError` | `src/Activecampaign/Errors/GetASingleRecordUsingExternalIdError.cs` |
| `RecordsExternal400ErrorGetASingleRecordUsingExternalId` | `src/Activecampaign/Models/RecordsExternal400ErrorGetASingleRecordUsingExternalId.cs` |

### GetConnection

- **Auth**: `options.ApiToken`
- **Signature**: `GetConnection(GetConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ConnectionsResponse`
- **Error**: `ApiException<GetConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectionRequest` | `src/Activecampaign/Requests/Other/GetConnectionRequest.cs` |
| `ConnectionsResponse` | `src/Activecampaign/Models/ConnectionsResponse.cs` |
| `GetConnectionError` | `src/Activecampaign/Errors/GetConnectionError.cs` |

### GetContactByEventId

- **Auth**: `options.ApiToken`
- **Signature**: `GetContactByEventId(GetContactByEventIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Returns**: `TrackingLogsContactResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetContactByEventIdRequest` | `src/Activecampaign/Requests/Other/GetContactByEventIdRequest.cs` |
| `TrackingLogsContactResponse` | `src/Activecampaign/Models/TrackingLogsContactResponse.cs` |

### GetEditorMarkup

- **Auth**: `options.ApiToken`
- **Signature**: `GetEditorMarkup(GetEditorMarkupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MessageId`
- **Returns**: `ContentEditorMarkupResponse`
- **Error**: `ApiException<GetEditorMarkupError>` — **Case A (typed)**
- **Error accessors**: `TryGetContentEditorMarkup404ErrorGetEditorMarkup([NotNullWhen(true)] out ContentEditorMarkup404ErrorGetEditorMarkup? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEditorMarkupRequest` | `src/Activecampaign/Requests/Other/GetEditorMarkupRequest.cs` |
| `ContentEditorMarkupResponse` | `src/Activecampaign/Models/ContentEditorMarkupResponse.cs` |
| `GetEditorMarkupError` | `src/Activecampaign/Errors/GetEditorMarkupError.cs` |
| `ContentEditorMarkup404ErrorGetEditorMarkup` | `src/Activecampaign/Models/ContentEditorMarkup404ErrorGetEditorMarkup.cs` |

### ListAllConnections

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllConnections(ListAllConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[service]` ← `FiltersService`, `filters[externalid]` ← `FiltersExternalid`
- **Returns**: `ConnectionsResponseListAllConnections`
- **Error**: `ApiException<ListAllConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllConnectionsRequest` | `src/Activecampaign/Requests/Other/ListAllConnectionsRequest.cs` |
| `ConnectionsResponseListAllConnections` | `src/Activecampaign/Models/ConnectionsResponseListAllConnections.cs` |
| `ListAllConnectionsError` | `src/Activecampaign/Errors/ListAllConnectionsError.cs` |

### ListAllEmailActivities

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllEmailActivities(ListAllEmailActivitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[subscriberid]` ← `FiltersSubscriberid`, `filters[dealId]` ← `FiltersDealId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ListAllEmailActivitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllEmailActivitiesRequest` | `src/Activecampaign/Requests/Other/ListAllEmailActivitiesRequest.cs` |
| `ListAllEmailActivitiesError` | `src/Activecampaign/Errors/ListAllEmailActivitiesError.cs` |

### ListAllWhitelistedDomains

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllWhitelistedDomains(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PrismUrlWhitelistingsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PrismUrlWhitelistingsResponse` | `src/Activecampaign/Models/PrismUrlWhitelistingsResponse.cs` |

### ListContactActivities

- **Auth**: `options.ApiToken`
- **Signature**: `ListContactActivities(ListContactActivitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `contact` ← `Contact`, `after` ← `After`, `include` ← `Include`, `orders[tstamp]` ← `OrdersTstamp`, `emails` ← `Emails`
- **Returns**: `JsonElement`
- **Error**: `ApiException<ListContactActivitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContactActivitiesRequest` | `src/Activecampaign/Requests/Other/ListContactActivitiesRequest.cs` |
| `ListContactActivitiesError` | `src/Activecampaign/Errors/ListContactActivitiesError.cs` |

### LocalEvents

- **Auth**: `options.ApiToken`
- **Signature**: `LocalEvents(LocalEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<LocalEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetLocalevent403ErrorLocalEvents([NotNullWhen(true)] out Localevent403ErrorLocalEvents? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LocalEventsRequest` | `src/Activecampaign/Requests/Other/LocalEventsRequest.cs` |
| `LocaleventRequest` | `src/Activecampaign/Models/LocaleventRequest.cs` |
| `LocalEventsError` | `src/Activecampaign/Errors/LocalEventsError.cs` |
| `Localevent403ErrorLocalEvents` | `src/Activecampaign/Models/Localevent403ErrorLocalEvents.cs` |

### PersonalizationTags

- **Auth**: `options.ApiToken`
- **Signature**: `PersonalizationTags(PersonalizationTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `scope` ← `Scope`, `campaignId` ← `CampaignId`
- **Returns**: `IReadOnlyList<StripoPersonalizationTagsResponse>`
- **Error**: `ApiException<PersonalizationTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PersonalizationTagsRequest` | `src/Activecampaign/Requests/Other/PersonalizationTagsRequest.cs` |
| `StripoPersonalizationTagsResponse` | `src/Activecampaign/Models/StripoPersonalizationTagsResponse.cs` |
| `PersonalizationTagsError` | `src/Activecampaign/Errors/PersonalizationTagsError.cs` |

### RemoveDomainFromWhitelist

- **Auth**: `options.ApiToken`
- **Signature**: `RemoveDomainFromWhitelist(RemoveDomainFromWhitelistRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RemoveDomainFromWhitelistRequest` | `src/Activecampaign/Requests/Other/RemoveDomainFromWhitelistRequest.cs` |

### RetrieveAContactsGeoIpAddress

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAContactsGeoIpAddress(RetrieveAContactsGeoIpAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GeoAddressId`
- **Returns**: `GeoIpsGeoAddressResponse`
- **Error**: `ApiException<RetrieveAContactsGeoIpAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetGeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress([NotNullWhen(true)] out GeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAContactsGeoIpAddressRequest` | `src/Activecampaign/Requests/Other/RetrieveAContactsGeoIpAddressRequest.cs` |
| `GeoIpsGeoAddressResponse` | `src/Activecampaign/Models/GeoIpsGeoAddressResponse.cs` |
| `RetrieveAContactsGeoIpAddressError` | `src/Activecampaign/Errors/RetrieveAContactsGeoIpAddressError.cs` |
| `GeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress` | `src/Activecampaign/Models/GeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress.cs` |

### SetConfig

- **Auth**: `options.ApiToken`
- **Signature**: `SetConfig(SetConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ConfigsResponse`
- **Error**: `ApiException<SetConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetConfigs404ErrorSetConfig([NotNullWhen(true)] out Configs404ErrorSetConfig? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetConfigRequest` | `src/Activecampaign/Requests/Other/SetConfigRequest.cs` |
| `ConfigsResponse` | `src/Activecampaign/Models/ConfigsResponse.cs` |
| `SetConfigError` | `src/Activecampaign/Errors/SetConfigError.cs` |
| `Configs404ErrorSetConfig` | `src/Activecampaign/Models/Configs404ErrorSetConfig.cs` |

### StripoConfig

- **Auth**: `options.ApiToken`
- **Signature**: `StripoConfig(StripoConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `campaignId` ← `CampaignId`
- **Returns**: `StripoConfigResponse`
- **Error**: `ApiException<StripoConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetStripoConfig422ErrorStripoConfig([NotNullWhen(true)] out StripoConfig422ErrorStripoConfig? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StripoConfigRequest` | `src/Activecampaign/Requests/Other/StripoConfigRequest.cs` |
| `StripoConfigResponse` | `src/Activecampaign/Models/StripoConfigResponse.cs` |
| `StripoConfigError` | `src/Activecampaign/Errors/StripoConfigError.cs` |
| `StripoConfig422ErrorStripoConfig` | `src/Activecampaign/Models/StripoConfig422ErrorStripoConfig.cs` |

### UpdateConnection

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateConnection(UpdateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ConnectionsResponseUpdateConnection`
- **Error**: `ApiException<UpdateConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectionRequest` | `src/Activecampaign/Requests/Other/UpdateConnectionRequest.cs` |
| `ConnectionsRequestUpdateConnection` | `src/Activecampaign/Models/ConnectionsRequestUpdateConnection.cs` |
| `ConnectionsResponseUpdateConnection` | `src/Activecampaign/Models/ConnectionsResponseUpdateConnection.cs` |
| `UpdateConnectionError` | `src/Activecampaign/Errors/UpdateConnectionError.cs` |

