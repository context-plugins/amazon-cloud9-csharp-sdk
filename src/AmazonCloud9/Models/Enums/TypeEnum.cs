using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

/// <summary>
/// The type of environment. Valid values include the following: ec2: An Amazon Elastic Compute Cloud (Amazon EC2) instance connects to the environment. ssh: Your own server connects to the environment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Ssh = new("ssh");

    public static readonly TypeEnum Ec2 = new("ec2");

    public TResult Match<TResult>(Func<TResult> onSsh, Func<TResult> onEc2, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ssh => onSsh(),
            _ when this == Ec2 => onEc2(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsh, Action onEc2, Action<string> otherwise)
    {
        if (this == Ssh) onSsh();
        else if (this == Ec2) onEc2();
        else otherwise(Value);
    }
}
