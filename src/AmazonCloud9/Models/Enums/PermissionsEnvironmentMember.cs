using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

/// <summary>
/// The type of environment member permissions associated with this environment member. Available values include: owner: Owns the environment. read-only: Has read-only access to the environment. read-write: Has read-write access to the environment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PermissionsEnvironmentMember>))]
public sealed class PermissionsEnvironmentMember : OpenStringEnum<PermissionsEnvironmentMember>
{
    private PermissionsEnvironmentMember(string value) : base(value)
    {
    }

    public static readonly PermissionsEnvironmentMember Owner = new("owner");

    public static readonly PermissionsEnvironmentMember ReadWrite = new("read-write");

    public static readonly PermissionsEnvironmentMember ReadOnly = new("read-only");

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
