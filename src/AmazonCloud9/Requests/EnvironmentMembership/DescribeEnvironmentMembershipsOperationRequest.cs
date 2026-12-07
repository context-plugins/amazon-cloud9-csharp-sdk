using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Requests.EnvironmentMembership;

/// <summary>
/// The inputs of the DescribeEnvironmentMemberships operation.
/// </summary>
public sealed record DescribeEnvironmentMembershipsOperationRequest
{
    public required XAmzTargetDescribeEnvironmentMemberships XAmzTarget { get; init; }
}
