using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateEnvironmentEc2>))]
public sealed class XAmzTargetCreateEnvironmentEc2 : OpenStringEnum<XAmzTargetCreateEnvironmentEc2>
{
    private XAmzTargetCreateEnvironmentEc2(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateEnvironmentEc2 AwsCloud9WorkspaceManagementServiceCreateEnvironmentEc2 = new(
        "AWSCloud9WorkspaceManagementService.CreateEnvironmentEC2");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceCreateEnvironmentEc2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceCreateEnvironmentEc2 => onAwsCloud9WorkspaceManagementServiceCreateEnvironmentEc2(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceCreateEnvironmentEc2, Action<string> otherwise)
    {
        if (this ==
            AwsCloud9WorkspaceManagementServiceCreateEnvironmentEc2) onAwsCloud9WorkspaceManagementServiceCreateEnvironmentEc2();
        else otherwise(Value);
    }
}
