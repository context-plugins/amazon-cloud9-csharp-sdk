using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PermissionsDescribeEnvironmentMembershipsRequest>))]
public sealed class PermissionsDescribeEnvironmentMembershipsRequest : OpenStringEnum<PermissionsDescribeEnvironmentMembershipsRequest>
{
    private PermissionsDescribeEnvironmentMembershipsRequest(string value) : base(value)
    {
    }

    public static readonly PermissionsDescribeEnvironmentMembershipsRequest Owner = new("owner");

    public static readonly PermissionsDescribeEnvironmentMembershipsRequest ReadWrite = new("read-write");

    public static readonly PermissionsDescribeEnvironmentMembershipsRequest ReadOnly = new("read-only");

    public TResult Match<TResult>(Func<TResult> onOwner,
        Func<TResult> onReadWrite,
        Func<TResult> onReadOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Owner => onOwner(),
            _ when this == ReadWrite => onReadWrite(),
            _ when this == ReadOnly => onReadOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onOwner, Action onReadWrite, Action onReadOnly, Action<string> otherwise)
    {
        if (this == Owner) onOwner();
        else if (this == ReadWrite) onReadWrite();
        else if (this == ReadOnly) onReadOnly();
        else otherwise(Value);
    }
}
