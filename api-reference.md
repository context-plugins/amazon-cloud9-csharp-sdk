# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCloud9Client](src/AmazonCloud9/AmazonCloud9Client.cs)

## EnvironmentMembership

> Source: [EnvironmentMembership](src/AmazonCloud9/Api/EnvironmentMembership.cs)

<details>
<summary><code>Task CreateEnvironmentMembership(CreateEnvironmentMembershipOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds an environment member to an Cloud9 development environment. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EnvironmentMembership.CreateEnvironmentMembership(new CreateEnvironmentMembershipOperationRequest
    {
        XAmzTarget = XAmzTarget.AwsCloud9WorkspaceManagementServiceCreateEnvironmentMembership,
    });
}
catch (ApiException<CreateEnvironmentMembershipError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEnvironmentMembershipOperationRequest](src/AmazonCloud9/Requests/EnvironmentMembership/CreateEnvironmentMembershipOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[CreateEnvironmentMembershipError](src/AmazonCloud9/Errors/CreateEnvironmentMembershipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEnvironmentMembership(DeleteEnvironmentMembershipOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an environment member from a development environment. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EnvironmentMembership.DeleteEnvironmentMembership(new DeleteEnvironmentMembershipOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteEnvironmentMembership.AwsCloud9WorkspaceManagementServiceDeleteEnvironmentMembership,
    });
}
catch (ApiException<DeleteEnvironmentMembershipError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEnvironmentMembershipOperationRequest](src/AmazonCloud9/Requests/EnvironmentMembership/DeleteEnvironmentMembershipOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[DeleteEnvironmentMembershipError](src/AmazonCloud9/Errors/DeleteEnvironmentMembershipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEnvironmentMemberships(DescribeEnvironmentMembershipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about environment members for an Cloud9 development environment. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EnvironmentMembership.DescribeEnvironmentMemberships(new DescribeEnvironmentMembershipsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEnvironmentMemberships.AwsCloud9WorkspaceManagementServiceDescribeEnvironmentMemberships,
    });
}
catch (ApiException<DescribeEnvironmentMembershipsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEnvironmentMembershipsOperationRequest](src/AmazonCloud9/Requests/EnvironmentMembership/DescribeEnvironmentMembershipsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[DescribeEnvironmentMembershipsError](src/AmazonCloud9/Errors/DescribeEnvironmentMembershipsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateEnvironmentMembership(UpdateEnvironmentMembershipOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes the settings of an existing environment member for an Cloud9 development environment. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EnvironmentMembership.UpdateEnvironmentMembership(new UpdateEnvironmentMembershipOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateEnvironmentMembership.AwsCloud9WorkspaceManagementServiceUpdateEnvironmentMembership,
    });
}
catch (ApiException<UpdateEnvironmentMembershipError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEnvironmentMembershipOperationRequest](src/AmazonCloud9/Requests/EnvironmentMembership/UpdateEnvironmentMembershipOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[UpdateEnvironmentMembershipError](src/AmazonCloud9/Errors/UpdateEnvironmentMembershipError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Environments

> Source: [Environments](src/AmazonCloud9/Api/Environments.cs)

<details>
<summary><code>Task CreateEnvironmentEc2(CreateEnvironmentEc2OperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Cloud9 development environment, launches an Amazon Elastic Compute Cloud (Amazon EC2) instance, and then connects from the instance to the environment. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Environments.CreateEnvironmentEc2(new CreateEnvironmentEc2OperationRequest
    {
        XAmzTarget = XAmzTargetCreateEnvironmentEc2.AwsCloud9WorkspaceManagementServiceCreateEnvironmentEc2,
    });
}
catch (ApiException<CreateEnvironmentEc2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEnvironmentEc2OperationRequest](src/AmazonCloud9/Requests/Environments/CreateEnvironmentEc2OperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[CreateEnvironmentEc2Error](src/AmazonCloud9/Errors/CreateEnvironmentEc2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEnvironment(DeleteEnvironmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Cloud9 development environment. If an Amazon EC2 instance is connected to the environment, also terminates the instance. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Environments.DeleteEnvironment(new DeleteEnvironmentOperationRequest
    {
        XAmzTarget = XAmzTargetAwsCloud9EnvironmentsApi.AwsCloud9WorkspaceManagementServiceDeleteEnvironment,
    });
}
catch (ApiException<DeleteEnvironmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEnvironmentOperationRequest](src/AmazonCloud9/Requests/Environments/DeleteEnvironmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[DeleteEnvironmentError](src/AmazonCloud9/Errors/DeleteEnvironmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEnvironments(DescribeEnvironmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about Cloud9 development environments. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Environments.DescribeEnvironments(new DescribeEnvironmentsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEnvironments.AwsCloud9WorkspaceManagementServiceDescribeEnvironments,
    });
}
catch (ApiException<DescribeEnvironmentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEnvironmentsOperationRequest](src/AmazonCloud9/Requests/Environments/DescribeEnvironmentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[DescribeEnvironmentsError](src/AmazonCloud9/Errors/DescribeEnvironmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListEnvironments(ListEnvironmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of Cloud9 development environment identifiers. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more" Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Environments.ListEnvironments(new ListEnvironmentsOperationRequest
    {
        XAmzTarget = XAmzTargetListEnvironments.AwsCloud9WorkspaceManagementServiceListEnvironments,
    });
}
catch (ApiException<ListEnvironmentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEnvironmentsOperationRequest](src/AmazonCloud9/Requests/Environments/ListEnvironmentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[ListEnvironmentsError](src/AmazonCloud9/Errors/ListEnvironmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateEnvironment(UpdateEnvironmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes the settings of an existing Cloud9 development environment. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Environments.UpdateEnvironment(new UpdateEnvironmentOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateEnvironment.AwsCloud9WorkspaceManagementServiceUpdateEnvironment,
    });
}
catch (ApiException<UpdateEnvironmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEnvironmentOperationRequest](src/AmazonCloud9/Requests/Environments/UpdateEnvironmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[UpdateEnvironmentError](src/AmazonCloud9/Errors/UpdateEnvironmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCloud9/Api/Operations.cs)

<details>
<summary><code>Task CreateEnvironmentEc22(CreateEnvironmentEc22Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Cloud9 development environment, launches an Amazon Elastic Compute Cloud (Amazon EC2) instance, and then connects from the instance to the environment. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreateEnvironmentEc22(new CreateEnvironmentEc22Request
    {
        XAmzTarget = XAmzTargetCreateEnvironmentEc2.AwsCloud9WorkspaceManagementServiceCreateEnvironmentEc2,
    });
}
catch (ApiException<CreateEnvironmentEc22Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEnvironmentEc22Request](src/AmazonCloud9/Requests/Operations/CreateEnvironmentEc22Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[CreateEnvironmentEc22Error](src/AmazonCloud9/Errors/CreateEnvironmentEc22Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEnvironmentStatus(DescribeEnvironmentStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets status information for an Cloud9 development environment. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEnvironmentStatus(new DescribeEnvironmentStatusOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEnvironmentStatus.AwsCloud9WorkspaceManagementServiceDescribeEnvironmentStatus,
    });
}
catch (ApiException<DescribeEnvironmentStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEnvironmentStatusOperationRequest](src/AmazonCloud9/Requests/Operations/DescribeEnvironmentStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[DescribeEnvironmentStatusError](src/AmazonCloud9/Errors/DescribeEnvironmentStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of the tags associated with an Cloud9 development environment. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.AwsCloud9WorkspaceManagementServiceListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonCloud9/Requests/Operations/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonCloud9/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tags to an Cloud9 development environment. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more" Tags that you add to an Cloud9 environment by using this method will NOT be automatically propagated to underlying resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.AwsCloud9WorkspaceManagementServiceTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonCloud9/Requests/Operations/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonCloud9/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from an Cloud9 development environment. Cloud9 is no longer available to new customers. Existing customers of Cloud9 can continue to use the service as normal. Learn more"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.AwsCloud9WorkspaceManagementServiceUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonCloud9/Requests/Operations/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloud9/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonCloud9/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

