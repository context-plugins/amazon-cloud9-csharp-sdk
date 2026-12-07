<!-- Generated file — do not edit; regenerated with the SDK. -->

# Environments — operations

Accessor: `client.Environments` · Source: `src/AmazonCloud9/Api/Environments.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEnvironmentEc2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEnvironmentEc2(CreateEnvironmentEc2OperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateEnvironmentEc2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEnvironmentEc2OperationRequest` | `src/AmazonCloud9/Requests/Environments/CreateEnvironmentEc2OperationRequest.cs` |
| `XAmzTargetCreateEnvironmentEc2` | `src/AmazonCloud9/Models/Enums/XAmzTargetCreateEnvironmentEc2.cs` |
| `CreateEnvironmentEc2Error` | `src/AmazonCloud9/Errors/CreateEnvironmentEc2Error.cs` |

### DeleteEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEnvironment(DeleteEnvironmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEnvironmentOperationRequest` | `src/AmazonCloud9/Requests/Environments/DeleteEnvironmentOperationRequest.cs` |
| `XAmzTargetAwsCloud9EnvironmentsApi` | `src/AmazonCloud9/Models/Enums/XAmzTargetAwsCloud9EnvironmentsApi.cs` |
| `DeleteEnvironmentError` | `src/AmazonCloud9/Errors/DeleteEnvironmentError.cs` |

### DescribeEnvironments

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEnvironments(DescribeEnvironmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEnvironmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEnvironmentsOperationRequest` | `src/AmazonCloud9/Requests/Environments/DescribeEnvironmentsOperationRequest.cs` |
| `XAmzTargetDescribeEnvironments` | `src/AmazonCloud9/Models/Enums/XAmzTargetDescribeEnvironments.cs` |
| `DescribeEnvironmentsError` | `src/AmazonCloud9/Errors/DescribeEnvironmentsError.cs` |

### ListEnvironments

- **Auth**: `options.Sigv4`
- **Signature**: `ListEnvironments(ListEnvironmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListEnvironmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEnvironmentsOperationRequest` | `src/AmazonCloud9/Requests/Environments/ListEnvironmentsOperationRequest.cs` |
| `XAmzTargetListEnvironments` | `src/AmazonCloud9/Models/Enums/XAmzTargetListEnvironments.cs` |
| `ListEnvironmentsError` | `src/AmazonCloud9/Errors/ListEnvironmentsError.cs` |

### UpdateEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEnvironment(UpdateEnvironmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEnvironmentOperationRequest` | `src/AmazonCloud9/Requests/Environments/UpdateEnvironmentOperationRequest.cs` |
| `XAmzTargetUpdateEnvironment` | `src/AmazonCloud9/Models/Enums/XAmzTargetUpdateEnvironment.cs` |
| `UpdateEnvironmentError` | `src/AmazonCloud9/Errors/UpdateEnvironmentError.cs` |

