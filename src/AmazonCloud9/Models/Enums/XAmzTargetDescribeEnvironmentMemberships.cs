using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEnvironmentMemberships>))]
public sealed class XAmzTargetDescribeEnvironmentMemberships : OpenStringEnum<XAmzTargetDescribeEnvironmentMemberships>
{
    private XAmzTargetDescribeEnvironmentMemberships(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEnvironmentMemberships AwsCloud9WorkspaceManagementServiceDescribeEnvironmentMemberships = new(
        "AWSCloud9WorkspaceManagementService.DescribeEnvironmentMemberships");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceDescribeEnvironmentMemberships,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceDescribeEnvironmentMemberships => onAwsCloud9WorkspaceManagementServiceDescribeEnvironmentMemberships(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceDescribeEnvironmentMemberships,
        Action<string> otherwise)
    {
        if (this ==
            AwsCloud9WorkspaceManagementServiceDescribeEnvironmentMemberships) onAwsCloud9WorkspaceManagementServiceDescribeEnvironmentMemberships();
        else otherwise(Value);
    }
}
