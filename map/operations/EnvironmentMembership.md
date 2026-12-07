<!-- Generated file — do not edit; regenerated with the SDK. -->

# EnvironmentMembership — operations

Accessor: `client.EnvironmentMembership` · Source: `src/AmazonCloud9/Api/EnvironmentMembership.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEnvironmentMembership

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEnvironmentMembership(CreateEnvironmentMembershipOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateEnvironmentMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEnvironmentMembershipOperationRequest` | `src/AmazonCloud9/Requests/EnvironmentMembership/CreateEnvironmentMembershipOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonCloud9/Models/Enums/XAmzTarget.cs` |
| `CreateEnvironmentMembershipError` | `src/AmazonCloud9/Errors/CreateEnvironmentMembershipError.cs` |

### DeleteEnvironmentMembership

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEnvironmentMembership(DeleteEnvironmentMembershipOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEnvironmentMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEnvironmentMembershipOperationRequest` | `src/AmazonCloud9/Requests/EnvironmentMembership/DeleteEnvironmentMembershipOperationRequest.cs` |
| `XAmzTargetDeleteEnvironmentMembership` | `src/AmazonCloud9/Models/Enums/XAmzTargetDeleteEnvironmentMembership.cs` |
| `DeleteEnvironmentMembershipError` | `src/AmazonCloud9/Errors/DeleteEnvironmentMembershipError.cs` |

### DescribeEnvironmentMemberships

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEnvironmentMemberships(DescribeEnvironmentMembershipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEnvironmentMembershipsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEnvironmentMembershipsOperationRequest` | `src/AmazonCloud9/Requests/EnvironmentMembership/DescribeEnvironmentMembershipsOperationRequest.cs` |
| `XAmzTargetDescribeEnvironmentMemberships` | `src/AmazonCloud9/Models/Enums/XAmzTargetDescribeEnvironmentMemberships.cs` |
| `DescribeEnvironmentMembershipsError` | `src/AmazonCloud9/Errors/DescribeEnvironmentMembershipsError.cs` |

### UpdateEnvironmentMembership

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEnvironmentMembership(UpdateEnvironmentMembershipOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateEnvironmentMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEnvironmentMembershipOperationRequest` | `src/AmazonCloud9/Requests/EnvironmentMembership/UpdateEnvironmentMembershipOperationRequest.cs` |
| `XAmzTargetUpdateEnvironmentMembership` | `src/AmazonCloud9/Models/Enums/XAmzTargetUpdateEnvironmentMembership.cs` |
| `UpdateEnvironmentMembershipError` | `src/AmazonCloud9/Errors/UpdateEnvironmentMembershipError.cs` |

