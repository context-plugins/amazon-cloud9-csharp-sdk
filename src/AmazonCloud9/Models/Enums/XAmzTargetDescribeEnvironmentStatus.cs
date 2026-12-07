using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEnvironmentStatus>))]
public sealed class XAmzTargetDescribeEnvironmentStatus : OpenStringEnum<XAmzTargetDescribeEnvironmentStatus>
{
    private XAmzTargetDescribeEnvironmentStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEnvironmentStatus AwsCloud9WorkspaceManagementServiceDescribeEnvironmentStatus = new(
        "AWSCloud9WorkspaceManagementService.DescribeEnvironmentStatus");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceDescribeEnvironmentStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceDescribeEnvironmentStatus => onAwsCloud9WorkspaceManagementServiceDescribeEnvironmentStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceDescribeEnvironmentStatus, Action<string> otherwise)
    {
        if (this ==
            AwsCloud9WorkspaceManagementServiceDescribeEnvironmentStatus) onAwsCloud9WorkspaceManagementServiceDescribeEnvironmentStatus();
        else otherwise(Value);
    }
}
