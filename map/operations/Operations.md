<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCloud9/Api/Operations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEnvironmentEc22

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEnvironmentEc22(CreateEnvironmentEc22Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateEnvironmentEc22Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEnvironmentEc22Request` | `src/AmazonCloud9/Requests/Operations/CreateEnvironmentEc22Request.cs` |
| `XAmzTargetCreateEnvironmentEc2` | `src/AmazonCloud9/Models/Enums/XAmzTargetCreateEnvironmentEc2.cs` |
| `CreateEnvironmentEc22Error` | `src/AmazonCloud9/Errors/CreateEnvironmentEc22Error.cs` |

### DescribeEnvironmentStatus

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEnvironmentStatus(DescribeEnvironmentStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEnvironmentStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEnvironmentStatusOperationRequest` | `src/AmazonCloud9/Requests/Operations/DescribeEnvironmentStatusOperationRequest.cs` |
| `XAmzTargetDescribeEnvironmentStatus` | `src/AmazonCloud9/Models/Enums/XAmzTargetDescribeEnvironmentStatus.cs` |
| `DescribeEnvironmentStatusError` | `src/AmazonCloud9/Errors/DescribeEnvironmentStatusError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonCloud9/Requests/Operations/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonCloud9/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonCloud9/Errors/ListTagsForResourceError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonCloud9/Requests/Operations/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonCloud9/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonCloud9/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonCloud9/Requests/Operations/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonCloud9/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonCloud9/Errors/UntagResourceError.cs` |

