using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Requests.Operations;

/// <summary>
/// The inputs of the DescribeEnvironmentStatus operation.
/// </summary>
public sealed record DescribeEnvironmentStatusOperationRequest
{
    public required XAmzTargetDescribeEnvironmentStatus XAmzTarget { get; init; }
}
