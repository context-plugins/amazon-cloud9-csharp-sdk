using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Requests.Environments;

/// <summary>
/// The inputs of the DescribeEnvironments operation.
/// </summary>
public sealed record DescribeEnvironmentsOperationRequest
{
    public required XAmzTargetDescribeEnvironments XAmzTarget { get; init; }
}
