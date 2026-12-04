<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ecommerce — operations

Accessor: `client.Ecommerce` · Source: `src/Activecampaign/Api/Ecommerce.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCustomer

- **Auth**: `options.ApiToken`
- **Signature**: `CreateCustomer(CreateCustomerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EcomCustomersResponse`
- **Error**: `ApiException<CreateCustomerError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomerRequest` | `src/Activecampaign/Requests/Ecommerce/CreateCustomerRequest.cs` |
| `EcomCustomersRequest` | `src/Activecampaign/Models/EcomCustomersRequest.cs` |
| `EcomCustomersResponse` | `src/Activecampaign/Models/EcomCustomersResponse.cs` |
| `CreateCustomerError` | `src/Activecampaign/Errors/CreateCustomerError.cs` |

### CreateOrder

- **Auth**: `options.ApiToken`
- **Signature**: `CreateOrder(CreateOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EcomOrdersResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateOrderRequest` | `src/Activecampaign/Requests/Ecommerce/CreateOrderRequest.cs` |
| `EcomOrdersRequest` | `src/Activecampaign/Models/EcomOrdersRequest.cs` |
| `EcomOrdersResponse` | `src/Activecampaign/Models/EcomOrdersResponse.cs` |

### DeleteCustomer

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteCustomer(DeleteCustomerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteCustomerError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomerRequest` | `src/Activecampaign/Requests/Ecommerce/DeleteCustomerRequest.cs` |
| `DeleteCustomerError` | `src/Activecampaign/Errors/DeleteCustomerError.cs` |

### DeleteOrder

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteOrder(DeleteOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EcomOrderId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteOrderRequest` | `src/Activecampaign/Requests/Ecommerce/DeleteOrderRequest.cs` |

### GetCustomer

- **Auth**: `options.ApiToken`
- **Signature**: `GetCustomer(GetCustomerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `EcomCustomersResponseGetCustomer`
- **Error**: `ApiException<GetCustomerError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCustomerRequest` | `src/Activecampaign/Requests/Ecommerce/GetCustomerRequest.cs` |
| `EcomCustomersResponseGetCustomer` | `src/Activecampaign/Models/EcomCustomersResponseGetCustomer.cs` |
| `GetCustomerError` | `src/Activecampaign/Errors/GetCustomerError.cs` |

### GetOrder

- **Auth**: `options.ApiToken`
- **Signature**: `GetOrder(GetOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EcomOrderId`
- **Returns**: `EcomOrdersResponseGetOrder`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetOrderRequest` | `src/Activecampaign/Requests/Ecommerce/GetOrderRequest.cs` |
| `EcomOrdersResponseGetOrder` | `src/Activecampaign/Models/EcomOrdersResponseGetOrder.cs` |

### ListAllCustomers

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllCustomers(ListAllCustomersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[email]` ← `FiltersEmail`, `filters[externalid]` ← `FiltersExternalid`, `filters[connectionid]` ← `FiltersConnectionid`
- **Returns**: `EcomCustomersResponseListAllCustomers`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAllCustomersRequest` | `src/Activecampaign/Requests/Ecommerce/ListAllCustomersRequest.cs` |
| `EcomCustomersResponseListAllCustomers` | `src/Activecampaign/Models/EcomCustomersResponseListAllCustomers.cs` |

### ListAllOrders

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllOrders(ListAllOrdersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[connectionid]` ← `FiltersConnectionid`, `filters[externalid]` ← `FiltersExternalid`, `filters[externalcheckoutid]` ← `FiltersExternalcheckoutid`, `filters[email]` ← `FiltersEmail`, `filters[state]` ← `FiltersState`, `filters[customerid]` ← `FiltersCustomerid`, `filters[external_created_date]` ← `FiltersExternalCreatedDate`, `orders[connectionid]` ← `OrdersConnectionid`, `orders[externalid]` ← `OrdersExternalid`, `orders[externalcheckoutid]` ← `OrdersExternalcheckoutid`, `orders[email]` ← `OrdersEmail`, `orders[state]` ← `OrdersState`, `orders[customerid]` ← `OrdersCustomerid`, `orders[external_created_date]` ← `OrdersExternalCreatedDate`
- **Returns**: `JsonElement`
- **Error**: `ApiException<ListAllOrdersError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllOrdersRequest` | `src/Activecampaign/Requests/Ecommerce/ListAllOrdersRequest.cs` |
| `ListAllOrdersError` | `src/Activecampaign/Errors/ListAllOrdersError.cs` |

### ListEcomorderproducts

- **Auth**: `options.ApiToken`
- **Signature**: `ListEcomorderproducts(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EcomOrderProductsResponse`
- **Error**: `ApiException<ListEcomorderproductsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EcomOrderProductsResponse` | `src/Activecampaign/Models/EcomOrderProductsResponse.cs` |
| `ListEcomorderproductsError` | `src/Activecampaign/Errors/ListEcomorderproductsError.cs` |

### ListProductsForOrder

- **Auth**: `options.ApiToken`
- **Signature**: `ListProductsForOrder(ListProductsForOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `EcomOrdersOrderProductsResponse`
- **Error**: `ApiException<ListProductsForOrderError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProductsForOrderRequest` | `src/Activecampaign/Requests/Ecommerce/ListProductsForOrderRequest.cs` |
| `EcomOrdersOrderProductsResponse` | `src/Activecampaign/Models/EcomOrdersOrderProductsResponse.cs` |
| `ListProductsForOrderError` | `src/Activecampaign/Errors/ListProductsForOrderError.cs` |

### RetrieveAnEcomorderproduct

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAnEcomorderproduct(RetrieveAnEcomorderproductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `EcomOrderProductsResponseRetrieveAnEcomorderproduct`
- **Error**: `ApiException<RetrieveAnEcomorderproductError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetEcomOrderProducts404ErrorRetrieveAnEcomorderproduct([NotNullWhen(true)] out EcomOrderProducts404ErrorRetrieveAnEcomorderproduct? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAnEcomorderproductRequest` | `src/Activecampaign/Requests/Ecommerce/RetrieveAnEcomorderproductRequest.cs` |
| `EcomOrderProductsResponseRetrieveAnEcomorderproduct` | `src/Activecampaign/Models/EcomOrderProductsResponseRetrieveAnEcomorderproduct.cs` |
| `RetrieveAnEcomorderproductError` | `src/Activecampaign/Errors/RetrieveAnEcomorderproductError.cs` |
| `EcomOrderProducts404ErrorRetrieveAnEcomorderproduct` | `src/Activecampaign/Models/EcomOrderProducts404ErrorRetrieveAnEcomorderproduct.cs` |

### UpdateCustomer

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateCustomer(UpdateCustomerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `EcomCustomersResponseUpdateCustomer`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateCustomerRequest` | `src/Activecampaign/Requests/Ecommerce/UpdateCustomerRequest.cs` |
| `EcomCustomersRequestUpdateCustomer` | `src/Activecampaign/Models/EcomCustomersRequestUpdateCustomer.cs` |
| `EcomCustomersResponseUpdateCustomer` | `src/Activecampaign/Models/EcomCustomersResponseUpdateCustomer.cs` |

### UpdateOrder

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateOrder(UpdateOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `EcomOrdersResponseUpdateOrder`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateOrderRequest` | `src/Activecampaign/Requests/Ecommerce/UpdateOrderRequest.cs` |
| `EcomOrdersRequestUpdateOrder` | `src/Activecampaign/Models/EcomOrdersRequestUpdateOrder.cs` |
| `EcomOrdersResponseUpdateOrder` | `src/Activecampaign/Models/EcomOrdersResponseUpdateOrder.cs` |

