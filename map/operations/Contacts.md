<!-- Generated file — do not edit; regenerated with the SDK. -->

# Contacts — operations

Accessor: `client.Contacts` · Source: `src/Activecampaign/Api/Contacts.cs` · 36 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateANewContact

- **Auth**: `options.ApiToken`
- **Signature**: `CreateANewContact(CreateANewContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ContactsResponse`
- **Error**: `ApiException<CreateANewContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetContacts404ErrorModel([NotNullWhen(true)] out Contacts404ErrorModel? value)` [404] · `TryGetContacts422ErrorCreateANewContact([NotNullWhen(true)] out Contacts422ErrorCreateANewContact? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateANewContactRequest` | `src/Activecampaign/Requests/Contacts/CreateANewContactRequest.cs` |
| `ContactsRequest` | `src/Activecampaign/Models/ContactsRequest.cs` |
| `ContactsResponse` | `src/Activecampaign/Models/ContactsResponse.cs` |
| `CreateANewContactError` | `src/Activecampaign/Errors/CreateANewContactError.cs` |
| `Contacts404ErrorModel` | `src/Activecampaign/Models/Contacts404ErrorModel.cs` |
| `Contacts422ErrorCreateANewContact` | `src/Activecampaign/Models/Contacts422ErrorCreateANewContact.cs` |

### CreateASecondaryContact

- **Auth**: `options.ApiToken`
- **Signature**: `CreateASecondaryContact(CreateASecondaryContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ContactDealsResponse`
- **Error**: `ApiException<CreateASecondaryContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactDeals422ErrorModel([NotNullWhen(true)] out ContactDeals422ErrorModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateASecondaryContactRequest` | `src/Activecampaign/Requests/Contacts/CreateASecondaryContactRequest.cs` |
| `ContactDealsRequest` | `src/Activecampaign/Models/ContactDealsRequest.cs` |
| `ContactDealsResponse` | `src/Activecampaign/Models/ContactDealsResponse.cs` |
| `CreateASecondaryContactError` | `src/Activecampaign/Errors/CreateASecondaryContactError.cs` |
| `ContactDeals422ErrorModel` | `src/Activecampaign/Models/ContactDeals422ErrorModel.cs` |

### CreateContactTag

- **Auth**: `options.ApiToken`
- **Signature**: `CreateContactTag(CreateContactTagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ContactTagsResponse`
- **Error**: `ApiException<CreateContactTagError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactTags404ErrorCreateContactTag([NotNullWhen(true)] out ContactTags404ErrorCreateContactTag? value)` [404] · `TryGetContactTags422ErrorCreateContactTag([NotNullWhen(true)] out ContactTags422ErrorCreateContactTag? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContactTagRequest` | `src/Activecampaign/Requests/Contacts/CreateContactTagRequest.cs` |
| `ContactTagsRequest` | `src/Activecampaign/Models/ContactTagsRequest.cs` |
| `ContactTagsResponse` | `src/Activecampaign/Models/ContactTagsResponse.cs` |
| `CreateContactTagError` | `src/Activecampaign/Errors/CreateContactTagError.cs` |
| `ContactTags404ErrorCreateContactTag` | `src/Activecampaign/Models/ContactTags404ErrorCreateContactTag.cs` |
| `ContactTags422ErrorCreateContactTag` | `src/Activecampaign/Models/ContactTags422ErrorCreateContactTag.cs` |

### CreateNewContactautomation

- **Auth**: `options.ApiToken`
- **Signature**: `CreateNewContactautomation(CreateNewContactautomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ContactAutomationsResponse`
- **Error**: `ApiException<CreateNewContactautomationError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactAutomations403ErrorModel([NotNullWhen(true)] out ContactAutomations403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateNewContactautomationRequest` | `src/Activecampaign/Requests/Contacts/CreateNewContactautomationRequest.cs` |
| `ContactAutomationsRequest` | `src/Activecampaign/Models/ContactAutomationsRequest.cs` |
| `ContactAutomationsResponse` | `src/Activecampaign/Models/ContactAutomationsResponse.cs` |
| `CreateNewContactautomationError` | `src/Activecampaign/Errors/CreateNewContactautomationError.cs` |
| `ContactAutomations403ErrorModel` | `src/Activecampaign/Models/ContactAutomations403ErrorModel.cs` |

### DeleteAContactautomation

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAContactautomation(DeleteAContactautomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAContactautomationError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactAutomations403ErrorModel([NotNullWhen(true)] out ContactAutomations403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAContactautomationRequest` | `src/Activecampaign/Requests/Contacts/DeleteAContactautomationRequest.cs` |
| `DeleteAContactautomationError` | `src/Activecampaign/Errors/DeleteAContactautomationError.cs` |
| `ContactAutomations403ErrorModel` | `src/Activecampaign/Models/ContactAutomations403ErrorModel.cs` |

### DeleteASecondaryContact

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteASecondaryContact(DeleteASecondaryContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteASecondaryContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactDeals404ErrorModel([NotNullWhen(true)] out ContactDeals404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteASecondaryContactRequest` | `src/Activecampaign/Requests/Contacts/DeleteASecondaryContactRequest.cs` |
| `DeleteASecondaryContactError` | `src/Activecampaign/Errors/DeleteASecondaryContactError.cs` |
| `ContactDeals404ErrorModel` | `src/Activecampaign/Models/ContactDeals404ErrorModel.cs` |

### DeleteContact

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteContact(DeleteContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetContacts404ErrorModel([NotNullWhen(true)] out Contacts404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContactRequest` | `src/Activecampaign/Requests/Contacts/DeleteContactRequest.cs` |
| `DeleteContactError` | `src/Activecampaign/Errors/DeleteContactError.cs` |
| `Contacts404ErrorModel` | `src/Activecampaign/Models/Contacts404ErrorModel.cs` |

### GetContact

- **Auth**: `options.ApiToken`
- **Signature**: `GetContact(GetContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsResponseGetContact`
- **Error**: `ApiException<GetContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetContacts404ErrorModel([NotNullWhen(true)] out Contacts404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactRequest` | `src/Activecampaign/Requests/Contacts/GetContactRequest.cs` |
| `ContactsResponseGetContact` | `src/Activecampaign/Models/ContactsResponseGetContact.cs` |
| `GetContactError` | `src/Activecampaign/Errors/GetContactError.cs` |
| `Contacts404ErrorModel` | `src/Activecampaign/Models/Contacts404ErrorModel.cs` |

### GetContactsTrackingLogsevents

- **Auth**: `options.ApiToken`
- **Signature**: `GetContactsTrackingLogsevents(GetContactsTrackingLogseventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `ContactsTrackingLogsResponseGetContactsTrackingLogsevents`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetContactsTrackingLogseventsRequest` | `src/Activecampaign/Requests/Contacts/GetContactsTrackingLogseventsRequest.cs` |
| `ContactsTrackingLogsResponseGetContactsTrackingLogsevents` | `src/Activecampaign/Models/ContactsTrackingLogsResponseGetContactsTrackingLogsevents.cs` |

### ListAllContactAutomations

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllContactAutomations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ContactAutomationsResponseListAllContactAutomations`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ContactAutomationsResponseListAllContactAutomations` | `src/Activecampaign/Models/ContactAutomationsResponseListAllContactAutomations.cs` |

### ListAllContactautomationsForContact

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllContactautomationsForContact(ListAllContactautomationsForContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsContactAutomationsResponse`
- **Error**: `ApiException<ListAllContactautomationsForContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsContactAutomations404ErrorListAllContactautomationsForContact([NotNullWhen(true)] out ContactsContactAutomations404ErrorListAllContactautomationsForContact? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllContactautomationsForContactRequest` | `src/Activecampaign/Requests/Contacts/ListAllContactautomationsForContactRequest.cs` |
| `ContactsContactAutomationsResponse` | `src/Activecampaign/Models/ContactsContactAutomationsResponse.cs` |
| `ListAllContactautomationsForContactError` | `src/Activecampaign/Errors/ListAllContactautomationsForContactError.cs` |
| `ContactsContactAutomations404ErrorListAllContactautomationsForContact` | `src/Activecampaign/Models/ContactsContactAutomations404ErrorListAllContactautomationsForContact.cs` |

### ListAllContacts

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllContacts(ListAllContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `ids` ← `Ids`, `email` ← `Email`, `email_like` ← `EmailLike`, `exclude` ← `Exclude`, `formid` ← `Formid`, `id_greater` ← `IdGreater`, `id_less` ← `IdLess`, `listid` ← `Listid`, `phone` ← `Phone`, `organization` ← `Organization`, `search` ← `Search`, `segmentid` ← `Segmentid`, `seriesid` ← `Seriesid`, `status` ← `Status`, `tagid` ← `Tagid`, `filters[created_before]` ← `FiltersCreatedBefore`, `filters[created_after]` ← `FiltersCreatedAfter`, `filters[updated_before]` ← `FiltersUpdatedBefore`, `filters[updated_after]` ← `FiltersUpdatedAfter`, `waitid` ← `Waitid`, `orders[id]` ← `OrdersId`, `orders[cdate]` ← `OrdersCdate`, `orders[email]` ← `OrdersEmail`, `orders[first_name]` ← `OrdersFirstName`, `orders[last_name]` ← `OrdersLastName`, `orders[name]` ← `OrdersName`, `orders[score]` ← `OrdersScore`, `in_group_lists` ← `InGroupLists`, `forceQuery` ← `ForceQuery`, `sortId` ← `SortId`
- **Returns**: `ContactsResponseListAllContactsOneOf`
- **Error**: `ApiException<ListAllContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllContactsRequest` | `src/Activecampaign/Requests/Contacts/ListAllContactsRequest.cs` |
| `OrdersId` | `src/Activecampaign/Models/Enums/OrdersId.cs` |
| `OrdersCdate` | `src/Activecampaign/Models/Enums/OrdersCdate.cs` |
| `OrdersEmail` | `src/Activecampaign/Models/Enums/OrdersEmail.cs` |
| `OrdersFirstName` | `src/Activecampaign/Models/Enums/OrdersFirstName.cs` |
| `OrdersLastName` | `src/Activecampaign/Models/Enums/OrdersLastName.cs` |
| `OrdersName` | `src/Activecampaign/Models/Enums/OrdersName.cs` |
| `OrdersScore` | `src/Activecampaign/Models/Enums/OrdersScore.cs` |
| `ForceQuery` | `src/Activecampaign/Models/Enums/ForceQuery.cs` |
| `ContactsResponseListAllContactsOneOf` | `src/Activecampaign/Models/AnyOf/ContactsResponseListAllContactsOneOf.cs` |
| `ListAllContactsError` | `src/Activecampaign/Errors/ListAllContactsError.cs` |

### ListAllSecondaryContacts

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllSecondaryContacts(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ContactDealsResponseListAllSecondaryContacts`
- **Error**: `ApiException<ListAllSecondaryContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactDealsResponseListAllSecondaryContacts` | `src/Activecampaign/Models/ContactDealsResponseListAllSecondaryContacts.cs` |
| `ListAllSecondaryContactsError` | `src/Activecampaign/Errors/ListAllSecondaryContactsError.cs` |

### RemoveAContactsTag

- **Auth**: `options.ApiToken`
- **Signature**: `RemoveAContactsTag(RemoveAContactsTagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RemoveAContactsTagError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactTags404ErrorRemoveAContactsTagModel([NotNullWhen(true)] out ContactTags404ErrorRemoveAContactsTagModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveAContactsTagRequest` | `src/Activecampaign/Requests/Contacts/RemoveAContactsTagRequest.cs` |
| `RemoveAContactsTagError` | `src/Activecampaign/Errors/RemoveAContactsTagError.cs` |
| `ContactTags404ErrorRemoveAContactsTagModel` | `src/Activecampaign/Models/ContactTags404ErrorRemoveAContactsTagModel.cs` |

### RetrieveAContactautomation

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAContactautomation(RetrieveAContactautomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactAutomationsResponseRetrieveAContactautomation`
- **Error**: `ApiException<RetrieveAContactautomationError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactAutomations404ErrorRetrieveAContactautomation([NotNullWhen(true)] out ContactAutomations404ErrorRetrieveAContactautomation? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAContactautomationRequest` | `src/Activecampaign/Requests/Contacts/RetrieveAContactautomationRequest.cs` |
| `ContactAutomationsResponseRetrieveAContactautomation` | `src/Activecampaign/Models/ContactAutomationsResponseRetrieveAContactautomation.cs` |
| `RetrieveAContactautomationError` | `src/Activecampaign/Errors/RetrieveAContactautomationError.cs` |
| `ContactAutomations404ErrorRetrieveAContactautomation` | `src/Activecampaign/Models/ContactAutomations404ErrorRetrieveAContactautomation.cs` |

### RetrieveAContactsScoreValue

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAContactsScoreValue(RetrieveAContactsScoreValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsScoreValuesResponse`
- **Error**: `ApiException<RetrieveAContactsScoreValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsScoreValues404ErrorRetrieveAContactsScoreValue([NotNullWhen(true)] out ContactsScoreValues404ErrorRetrieveAContactsScoreValue? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAContactsScoreValueRequest` | `src/Activecampaign/Requests/Contacts/RetrieveAContactsScoreValueRequest.cs` |
| `ContactsScoreValuesResponse` | `src/Activecampaign/Models/ContactsScoreValuesResponse.cs` |
| `RetrieveAContactsScoreValueError` | `src/Activecampaign/Errors/RetrieveAContactsScoreValueError.cs` |
| `ContactsScoreValues404ErrorRetrieveAContactsScoreValue` | `src/Activecampaign/Models/ContactsScoreValues404ErrorRetrieveAContactsScoreValue.cs` |

### RetrieveASecondaryContact

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveASecondaryContact(RetrieveASecondaryContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactDealsResponseRetrieveASecondaryContact`
- **Error**: `ApiException<RetrieveASecondaryContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactDeals404ErrorModel([NotNullWhen(true)] out ContactDeals404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveASecondaryContactRequest` | `src/Activecampaign/Requests/Contacts/RetrieveASecondaryContactRequest.cs` |
| `ContactDealsResponseRetrieveASecondaryContact` | `src/Activecampaign/Models/ContactDealsResponseRetrieveASecondaryContact.cs` |
| `RetrieveASecondaryContactError` | `src/Activecampaign/Errors/RetrieveASecondaryContactError.cs` |
| `ContactDeals404ErrorModel` | `src/Activecampaign/Models/ContactDeals404ErrorModel.cs` |

### RetrieveContactAccountContacts

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactAccountContacts(RetrieveContactAccountContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsAccountContactsResponse`
- **Error**: `ApiException<RetrieveContactAccountContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsAccountContacts404ErrorRetrieveContactAccountContacts([NotNullWhen(true)] out ContactsAccountContacts404ErrorRetrieveContactAccountContacts? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactAccountContactsRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactAccountContactsRequest.cs` |
| `ContactsAccountContactsResponse` | `src/Activecampaign/Models/ContactsAccountContactsResponse.cs` |
| `RetrieveContactAccountContactsError` | `src/Activecampaign/Errors/RetrieveContactAccountContactsError.cs` |
| `ContactsAccountContacts404ErrorRetrieveContactAccountContacts` | `src/Activecampaign/Models/ContactsAccountContacts404ErrorRetrieveContactAccountContacts.cs` |

### RetrieveContactAutomationEntryCounts

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactAutomationEntryCounts(RetrieveContactAutomationEntryCountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsAutomationEntryCountsResponse`
- **Error**: `ApiException<RetrieveContactAutomationEntryCountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts([NotNullWhen(true)] out ContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactAutomationEntryCountsRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactAutomationEntryCountsRequest.cs` |
| `ContactsAutomationEntryCountsResponse` | `src/Activecampaign/Models/ContactsAutomationEntryCountsResponse.cs` |
| `RetrieveContactAutomationEntryCountsError` | `src/Activecampaign/Errors/RetrieveContactAutomationEntryCountsError.cs` |
| `ContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts` | `src/Activecampaign/Models/ContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts.cs` |

### RetrieveContactBounceLogs

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactBounceLogs(RetrieveContactBounceLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsBounceLogsResponse`
- **Error**: `ApiException<RetrieveContactBounceLogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsBounceLogs404ErrorRetrieveContactBounceLogs([NotNullWhen(true)] out ContactsBounceLogs404ErrorRetrieveContactBounceLogs? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactBounceLogsRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactBounceLogsRequest.cs` |
| `ContactsBounceLogsResponse` | `src/Activecampaign/Models/ContactsBounceLogsResponse.cs` |
| `RetrieveContactBounceLogsError` | `src/Activecampaign/Errors/RetrieveContactBounceLogsError.cs` |
| `ContactsBounceLogs404ErrorRetrieveContactBounceLogs` | `src/Activecampaign/Models/ContactsBounceLogs404ErrorRetrieveContactBounceLogs.cs` |

### RetrieveContactData

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactData(RetrieveContactDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsContactDataResponse`
- **Error**: `ApiException<RetrieveContactDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsContactData404ErrorRetrieveContactData([NotNullWhen(true)] out ContactsContactData404ErrorRetrieveContactData? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactDataRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactDataRequest.cs` |
| `ContactsContactDataResponse` | `src/Activecampaign/Models/ContactsContactDataResponse.cs` |
| `RetrieveContactDataError` | `src/Activecampaign/Errors/RetrieveContactDataError.cs` |
| `ContactsContactData404ErrorRetrieveContactData` | `src/Activecampaign/Models/ContactsContactData404ErrorRetrieveContactData.cs` |

### RetrieveContactDeals

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactDeals(RetrieveContactDealsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsDealsResponse`
- **Error**: `ApiException<RetrieveContactDealsError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsDeals404ErrorRetrieveContactDeals([NotNullWhen(true)] out ContactsDeals404ErrorRetrieveContactDeals? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactDealsRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactDealsRequest.cs` |
| `ContactsDealsResponse` | `src/Activecampaign/Models/ContactsDealsResponse.cs` |
| `RetrieveContactDealsError` | `src/Activecampaign/Errors/RetrieveContactDealsError.cs` |
| `ContactsDeals404ErrorRetrieveContactDeals` | `src/Activecampaign/Models/ContactsDeals404ErrorRetrieveContactDeals.cs` |

### RetrieveContactDealsList

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactDealsList(RetrieveContactDealsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsContactDealsResponse`
- **Error**: `ApiException<RetrieveContactDealsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsContactDeals404ErrorRetrieveContactDealsList([NotNullWhen(true)] out ContactsContactDeals404ErrorRetrieveContactDealsList? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactDealsListRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactDealsListRequest.cs` |
| `ContactsContactDealsResponse` | `src/Activecampaign/Models/ContactsContactDealsResponse.cs` |
| `RetrieveContactDealsListError` | `src/Activecampaign/Errors/RetrieveContactDealsListError.cs` |
| `ContactsContactDeals404ErrorRetrieveContactDealsList` | `src/Activecampaign/Models/ContactsContactDeals404ErrorRetrieveContactDealsList.cs` |

### RetrieveContactFieldValues

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactFieldValues(RetrieveContactFieldValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsFieldValuesResponse`
- **Error**: `ApiException<RetrieveContactFieldValuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsFieldValues404ErrorRetrieveContactFieldValues([NotNullWhen(true)] out ContactsFieldValues404ErrorRetrieveContactFieldValues? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactFieldValuesRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactFieldValuesRequest.cs` |
| `ContactsFieldValuesResponse` | `src/Activecampaign/Models/ContactsFieldValuesResponse.cs` |
| `RetrieveContactFieldValuesError` | `src/Activecampaign/Errors/RetrieveContactFieldValuesError.cs` |
| `ContactsFieldValues404ErrorRetrieveContactFieldValues` | `src/Activecampaign/Models/ContactsFieldValues404ErrorRetrieveContactFieldValues.cs` |

### RetrieveContactGeoIps

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactGeoIps(RetrieveContactGeoIpsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsGeoIpsResponse`
- **Error**: `ApiException<RetrieveContactGeoIpsError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsGeoIps404ErrorRetrieveContactGeoIps([NotNullWhen(true)] out ContactsGeoIps404ErrorRetrieveContactGeoIps? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactGeoIpsRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactGeoIpsRequest.cs` |
| `ContactsGeoIpsResponse` | `src/Activecampaign/Models/ContactsGeoIpsResponse.cs` |
| `RetrieveContactGeoIpsError` | `src/Activecampaign/Errors/RetrieveContactGeoIpsError.cs` |
| `ContactsGeoIps404ErrorRetrieveContactGeoIps` | `src/Activecampaign/Models/ContactsGeoIps404ErrorRetrieveContactGeoIps.cs` |

### RetrieveContactGoals

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactGoals(RetrieveContactGoalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsContactGoalsResponse`
- **Error**: `ApiException<RetrieveContactGoalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsContactGoals404ErrorRetrieveContactGoals([NotNullWhen(true)] out ContactsContactGoals404ErrorRetrieveContactGoals? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactGoalsRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactGoalsRequest.cs` |
| `ContactsContactGoalsResponse` | `src/Activecampaign/Models/ContactsContactGoalsResponse.cs` |
| `RetrieveContactGoalsError` | `src/Activecampaign/Errors/RetrieveContactGoalsError.cs` |
| `ContactsContactGoals404ErrorRetrieveContactGoals` | `src/Activecampaign/Models/ContactsContactGoals404ErrorRetrieveContactGoals.cs` |

### RetrieveContactListMemberships

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactListMemberships(RetrieveContactListMembershipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsContactListsResponse`
- **Error**: `ApiException<RetrieveContactListMembershipsError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsContactLists404ErrorRetrieveContactListMemberships([NotNullWhen(true)] out ContactsContactLists404ErrorRetrieveContactListMemberships? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactListMembershipsRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactListMembershipsRequest.cs` |
| `ContactsContactListsResponse` | `src/Activecampaign/Models/ContactsContactListsResponse.cs` |
| `RetrieveContactListMembershipsError` | `src/Activecampaign/Errors/RetrieveContactListMembershipsError.cs` |
| `ContactsContactLists404ErrorRetrieveContactListMemberships` | `src/Activecampaign/Models/ContactsContactLists404ErrorRetrieveContactListMemberships.cs` |

### RetrieveContactLogs

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactLogs(RetrieveContactLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsContactLogsResponse`
- **Error**: `ApiException<RetrieveContactLogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsContactLogs404ErrorRetrieveContactLogs([NotNullWhen(true)] out ContactsContactLogs404ErrorRetrieveContactLogs? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactLogsRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactLogsRequest.cs` |
| `ContactsContactLogsResponse` | `src/Activecampaign/Models/ContactsContactLogsResponse.cs` |
| `RetrieveContactLogsError` | `src/Activecampaign/Errors/RetrieveContactLogsError.cs` |
| `ContactsContactLogs404ErrorRetrieveContactLogs` | `src/Activecampaign/Models/ContactsContactLogs404ErrorRetrieveContactLogs.cs` |

### RetrieveContactNotes

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactNotes(RetrieveContactNotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsNotesResponse`
- **Error**: `ApiException<RetrieveContactNotesError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsNotes404ErrorRetrieveContactNotes([NotNullWhen(true)] out ContactsNotes404ErrorRetrieveContactNotes? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactNotesRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactNotesRequest.cs` |
| `ContactsNotesResponse` | `src/Activecampaign/Models/ContactsNotesResponse.cs` |
| `RetrieveContactNotesError` | `src/Activecampaign/Errors/RetrieveContactNotesError.cs` |
| `ContactsNotes404ErrorRetrieveContactNotes` | `src/Activecampaign/Models/ContactsNotes404ErrorRetrieveContactNotes.cs` |

### RetrieveContactOrganization

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactOrganization(RetrieveContactOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsOrganizationResponse`
- **Error**: `ApiException<RetrieveContactOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsOrganization404ErrorRetrieveContactOrganization([NotNullWhen(true)] out ContactsOrganization404ErrorRetrieveContactOrganization? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactOrganizationRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactOrganizationRequest.cs` |
| `ContactsOrganizationResponse` | `src/Activecampaign/Models/ContactsOrganizationResponse.cs` |
| `RetrieveContactOrganizationError` | `src/Activecampaign/Errors/RetrieveContactOrganizationError.cs` |
| `ContactsOrganization404ErrorRetrieveContactOrganization` | `src/Activecampaign/Models/ContactsOrganization404ErrorRetrieveContactOrganization.cs` |

### RetrieveContactPlusAppend

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactPlusAppend(RetrieveContactPlusAppendRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsPlusAppendResponse`
- **Error**: `ApiException<RetrieveContactPlusAppendError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsPlusAppend404ErrorRetrieveContactPlusAppend([NotNullWhen(true)] out ContactsPlusAppend404ErrorRetrieveContactPlusAppend? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactPlusAppendRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactPlusAppendRequest.cs` |
| `ContactsPlusAppendResponse` | `src/Activecampaign/Models/ContactsPlusAppendResponse.cs` |
| `RetrieveContactPlusAppendError` | `src/Activecampaign/Errors/RetrieveContactPlusAppendError.cs` |
| `ContactsPlusAppend404ErrorRetrieveContactPlusAppend` | `src/Activecampaign/Models/ContactsPlusAppend404ErrorRetrieveContactPlusAppend.cs` |

### RetrieveContactTrackingLogs

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveContactTrackingLogs(RetrieveContactTrackingLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsTrackingLogsResponse`
- **Error**: `ApiException<RetrieveContactTrackingLogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactsTrackingLogs404ErrorRetrieveContactTrackingLogs([NotNullWhen(true)] out ContactsTrackingLogs404ErrorRetrieveContactTrackingLogs? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveContactTrackingLogsRequest` | `src/Activecampaign/Requests/Contacts/RetrieveContactTrackingLogsRequest.cs` |
| `ContactsTrackingLogsResponse` | `src/Activecampaign/Models/ContactsTrackingLogsResponse.cs` |
| `RetrieveContactTrackingLogsError` | `src/Activecampaign/Errors/RetrieveContactTrackingLogsError.cs` |
| `ContactsTrackingLogs404ErrorRetrieveContactTrackingLogs` | `src/Activecampaign/Models/ContactsTrackingLogs404ErrorRetrieveContactTrackingLogs.cs` |

### SyncAContactsData

- **Auth**: `options.ApiToken`
- **Signature**: `SyncAContactsData(SyncAContactsDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ContactSyncResponse`
- **Error**: `ApiException<SyncAContactsDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SyncAContactsDataRequest` | `src/Activecampaign/Requests/Contacts/SyncAContactsDataRequest.cs` |
| `ContactSyncRequest` | `src/Activecampaign/Models/ContactSyncRequest.cs` |
| `ContactSyncResponse` | `src/Activecampaign/Models/ContactSyncResponse.cs` |
| `SyncAContactsDataError` | `src/Activecampaign/Errors/SyncAContactsDataError.cs` |

### UpdateAContactNew

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateAContactNew(UpdateAContactNewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactsResponseUpdateAContactNew`
- **Error**: `ApiException<UpdateAContactNewError>` — **Case A (typed)**
- **Error accessors**: `TryGetContacts404ErrorModel([NotNullWhen(true)] out Contacts404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAContactNewRequest` | `src/Activecampaign/Requests/Contacts/UpdateAContactNewRequest.cs` |
| `ContactsRequestUpdateAContactNew` | `src/Activecampaign/Models/ContactsRequestUpdateAContactNew.cs` |
| `ContactsResponseUpdateAContactNew` | `src/Activecampaign/Models/ContactsResponseUpdateAContactNew.cs` |
| `UpdateAContactNewError` | `src/Activecampaign/Errors/UpdateAContactNewError.cs` |
| `Contacts404ErrorModel` | `src/Activecampaign/Models/Contacts404ErrorModel.cs` |

### UpdateASecondaryContact

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateASecondaryContact(UpdateASecondaryContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ContactDealsResponseUpdateASecondaryContactWithDeals`
- **Error**: `ApiException<UpdateASecondaryContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetContactDeals404ErrorModel([NotNullWhen(true)] out ContactDeals404ErrorModel? value)` [404] · `TryGetContactDeals422ErrorModel([NotNullWhen(true)] out ContactDeals422ErrorModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateASecondaryContactRequest` | `src/Activecampaign/Requests/Contacts/UpdateASecondaryContactRequest.cs` |
| `ContactDealsRequestUpdateASecondaryContact` | `src/Activecampaign/Models/ContactDealsRequestUpdateASecondaryContact.cs` |
| `ContactDealsResponseUpdateASecondaryContactWithDeals` | `src/Activecampaign/Models/ContactDealsResponseUpdateASecondaryContactWithDeals.cs` |
| `UpdateASecondaryContactError` | `src/Activecampaign/Errors/UpdateASecondaryContactError.cs` |
| `ContactDeals404ErrorModel` | `src/Activecampaign/Models/ContactDeals404ErrorModel.cs` |
| `ContactDeals422ErrorModel` | `src/Activecampaign/Models/ContactDeals422ErrorModel.cs` |

### UpdateListStatusForContact

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateListStatusForContact(UpdateListStatusForContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ContactListsResponse`
- **Error**: `ApiException<UpdateListStatusForContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateListStatusForContactRequest` | `src/Activecampaign/Requests/Contacts/UpdateListStatusForContactRequest.cs` |
| `ContactListsRequest` | `src/Activecampaign/Models/ContactListsRequest.cs` |
| `ContactListsResponse` | `src/Activecampaign/Models/ContactListsResponse.cs` |
| `UpdateListStatusForContactError` | `src/Activecampaign/Errors/UpdateListStatusForContactError.cs` |

