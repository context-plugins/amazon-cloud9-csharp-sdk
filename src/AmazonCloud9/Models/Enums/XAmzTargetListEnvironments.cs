using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEnvironments>))]
public sealed class XAmzTargetListEnvironments : OpenStringEnum<XAmzTargetListEnvironments>
{
    private XAmzTargetListEnvironments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEnvironments AwsCloud9WorkspaceManagementServiceListEnvironments = new(
        "AWSCloud9WorkspaceManagementService.ListEnvironments");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceListEnvironments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceListEnvironments => onAwsCloud9WorkspaceManagementServiceListEnvironments(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceListEnvironments, Action<string> otherwise)
    {
        if (this ==
            AwsCloud9WorkspaceManagementServiceListEnvironments) onAwsCloud9WorkspaceManagementServiceListEnvironments();
        else otherwise(Value);
    }
}
