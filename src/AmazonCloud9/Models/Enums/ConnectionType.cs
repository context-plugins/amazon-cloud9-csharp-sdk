using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

/// <summary>
/// The connection type used for connecting to an Amazon EC2 environment. Valid values are CONNECT_SSH (default) and CONNECT_SSM (connected through Amazon EC2 Systems Manager). For more information, see Accessing no-ingress EC2 instances with Amazon EC2 Systems Manager in the Cloud9 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionType>))]
public sealed class ConnectionType : OpenStringEnum<ConnectionType>
{
    private ConnectionType(string value) : base(value)
    {
    }

    public static readonly ConnectionType ConnectSsh = new("CONNECT_SSH");

    public static readonly ConnectionType ConnectSsm = new("CONNECT_SSM");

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
