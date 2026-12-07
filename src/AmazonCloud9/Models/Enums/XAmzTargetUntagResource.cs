using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource AwsCloud9WorkspaceManagementServiceUntagResource = new(
        "AWSCloud9WorkspaceManagementService.UntagResource");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceUntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceUntagResource => onAwsCloud9WorkspaceManagementServiceUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceUntagResource, Action<string> otherwise)
    {
        if (this ==
            AwsCloud9WorkspaceManagementServiceUntagResource) onAwsCloud9WorkspaceManagementServiceUntagResource();
        else otherwise(Value);
    }
}
