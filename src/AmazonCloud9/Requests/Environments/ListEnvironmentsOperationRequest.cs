using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Requests.Environments;

/// <summary>
/// The inputs of the ListEnvironments operation.
/// </summary>
public sealed record ListEnvironmentsOperationRequest
{
    public required XAmzTargetListEnvironments XAmzTarget { get; init; }
}
