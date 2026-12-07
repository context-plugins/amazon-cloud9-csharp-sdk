using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

/// <summary>
/// The connection type used for connecting to an Amazon EC2 environment. CONNECT_SSH is selected by default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionTypeEnvironment>))]
public sealed class ConnectionTypeEnvironment : OpenStringEnum<ConnectionTypeEnvironment>
{
    private ConnectionTypeEnvironment(string value) : base(value)
    {
    }

    public static readonly ConnectionTypeEnvironment ConnectSsh = new("CONNECT_SSH");

    public static readonly ConnectionTypeEnvironment ConnectSsm = new("CONNECT_SSM");

    public TResult Match<TResult>(Func<TResult> onConnectSsh,
        Func<TResult> onConnectSsm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConnectSsh => onConnectSsh(),
            _ when this == ConnectSsm => onConnectSsm(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnectSsh, Action onConnectSsm, Action<string> otherwise)
    {
        if (this == ConnectSsh) onConnectSsh();
        else if (this == ConnectSsm) onConnectSsm();
        else otherwise(Value);
    }
}
