using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

/// <summary>
/// The type of environment member permissions you want to associate with this environment member. Available values include: read-only: Has read-only access to the environment. read-write: Has read-write access to the environment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Permissions>))]
public sealed class Permissions : OpenStringEnum<Permissions>
{
    private Permissions(string value) : base(value)
    {
    }

    public static readonly Permissions ReadWrite = new("read-write");

    public static readonly Permissions ReadOnly = new("read-only");

    public TResult Match<TResult>(Func<TResult> onReadWrite,
        Func<TResult> onReadOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReadWrite => onReadWrite(),
            _ when this == ReadOnly => onReadOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onReadWrite, Action onReadOnly, Action<string> otherwise)
    {
        if (this == ReadWrite) onReadWrite();
        else if (this == ReadOnly) onReadOnly();
        else otherwise(Value);
    }
}
