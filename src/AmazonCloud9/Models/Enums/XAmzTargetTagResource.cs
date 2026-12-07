using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource AwsCloud9WorkspaceManagementServiceTagResource = new(
        "AWSCloud9WorkspaceManagementService.TagResource");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceTagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceTagResource => onAwsCloud9WorkspaceManagementServiceTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceTagResource, Action<string> otherwise)
    {
        if (this == AwsCloud9WorkspaceManagementServiceTagResource) onAwsCloud9WorkspaceManagementServiceTagResource();
        else otherwise(Value);
    }
}
