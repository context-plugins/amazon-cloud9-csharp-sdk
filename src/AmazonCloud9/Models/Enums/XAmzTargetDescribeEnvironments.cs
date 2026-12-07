using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEnvironments>))]
public sealed class XAmzTargetDescribeEnvironments : OpenStringEnum<XAmzTargetDescribeEnvironments>
{
    private XAmzTargetDescribeEnvironments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEnvironments AwsCloud9WorkspaceManagementServiceDescribeEnvironments = new(
        "AWSCloud9WorkspaceManagementService.DescribeEnvironments");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceDescribeEnvironments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceDescribeEnvironments => onAwsCloud9WorkspaceManagementServiceDescribeEnvironments(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceDescribeEnvironments, Action<string> otherwise)
    {
        if (this ==
            AwsCloud9WorkspaceManagementServiceDescribeEnvironments) onAwsCloud9WorkspaceManagementServiceDescribeEnvironments();
        else otherwise(Value);
    }
}
