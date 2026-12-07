using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

/// <summary>
/// The status of the environment. Available values include: connecting: The environment is connecting. creating: The environment is being created. deleting: The environment is being deleted. error: The environment is in an error state. ready: The environment is ready. stopped: The environment is stopped. stopping: The environment is stopping.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCloud9OperationsApi>))]
public sealed class StatusAwsCloud9OperationsApi : OpenStringEnum<StatusAwsCloud9OperationsApi>
{
    private StatusAwsCloud9OperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCloud9OperationsApi Error = new("error");

    public static readonly StatusAwsCloud9OperationsApi Creating = new("creating");

    public static readonly StatusAwsCloud9OperationsApi Connecting = new("connecting");

    public static readonly StatusAwsCloud9OperationsApi Ready = new("ready");

    public static readonly StatusAwsCloud9OperationsApi Stopping = new("stopping");

    public static readonly StatusAwsCloud9OperationsApi Stopped = new("stopped");

    public static readonly StatusAwsCloud9OperationsApi Deleting = new("deleting");

    public TResult Match<TResult>(Func<TResult> onError,
        Func<TResult> onCreating,
        Func<TResult> onConnecting,
        Func<TResult> onReady,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Error => onError(),
            _ when this == Creating => onCreating(),
            _ when this == Connecting => onConnecting(),
            _ when this == Ready => onReady(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onError,
        Action onCreating,
        Action onConnecting,
        Action onReady,
        Action onStopping,
        Action onStopped,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Error) onError();
        else if (this == Creating) onCreating();
        else if (this == Connecting) onConnecting();
        else if (this == Ready) onReady();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
