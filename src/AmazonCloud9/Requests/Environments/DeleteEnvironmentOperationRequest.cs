using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Requests.Environments;

/// <summary>
/// The inputs of the DeleteEnvironment operation.
/// </summary>
public sealed record DeleteEnvironmentOperationRequest
{
    public required XAmzTargetAwsCloud9EnvironmentsApi XAmzTarget { get; init; }
}
