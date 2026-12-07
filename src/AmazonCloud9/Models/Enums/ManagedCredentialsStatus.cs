using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

/// <summary>
/// Describes the status of Amazon Web Services managed temporary credentials for the Cloud9 environment. Available values are: ENABLED_ON_CREATE ENABLED_BY_OWNER DISABLED_BY_DEFAULT DISABLED_BY_OWNER DISABLED_BY_COLLABORATOR PENDING_REMOVAL_BY_COLLABORATOR PENDING_REMOVAL_BY_OWNER FAILED_REMOVAL_BY_COLLABORATOR ENABLED_BY_OWNER DISABLED_BY_DEFAULT
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagedCredentialsStatus>))]
public sealed class ManagedCredentialsStatus : OpenStringEnum<ManagedCredentialsStatus>
{
    private ManagedCredentialsStatus(string value) : base(value)
    {
    }

    public static readonly ManagedCredentialsStatus EnabledOnCreate = new("ENABLED_ON_CREATE");

    public static readonly ManagedCredentialsStatus EnabledByOwner = new("ENABLED_BY_OWNER");

    public static readonly ManagedCredentialsStatus DisabledByDefault = new("DISABLED_BY_DEFAULT");

    public static readonly ManagedCredentialsStatus DisabledByOwner = new("DISABLED_BY_OWNER");

    public static readonly ManagedCredentialsStatus DisabledByCollaborator = new("DISABLED_BY_COLLABORATOR");

    public static readonly ManagedCredentialsStatus PendingRemovalByCollaborator = new(
        "PENDING_REMOVAL_BY_COLLABORATOR");

    public static readonly ManagedCredentialsStatus PendingStartRemovalByCollaborator = new(
        "PENDING_START_REMOVAL_BY_COLLABORATOR");

    public static readonly ManagedCredentialsStatus PendingRemovalByOwner = new("PENDING_REMOVAL_BY_OWNER");

    public static readonly ManagedCredentialsStatus PendingStartRemovalByOwner = new("PENDING_START_REMOVAL_BY_OWNER");

    public static readonly ManagedCredentialsStatus FailedRemovalByCollaborator = new("FAILED_REMOVAL_BY_COLLABORATOR");

    public static readonly ManagedCredentialsStatus FailedRemovalByOwner = new("FAILED_REMOVAL_BY_OWNER");

    public TResult Match<TResult>(Func<TResult> onEnabledOnCreate,
        Func<TResult> onEnabledByOwner,
        Func<TResult> onDisabledByDefault,
        Func<TResult> onDisabledByOwner,
        Func<TResult> onDisabledByCollaborator,
        Func<TResult> onPendingRemovalByCollaborator,
        Func<TResult> onPendingStartRemovalByCollaborator,
        Func<TResult> onPendingRemovalByOwner,
        Func<TResult> onPendingStartRemovalByOwner,
        Func<TResult> onFailedRemovalByCollaborator,
        Func<TResult> onFailedRemovalByOwner,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EnabledOnCreate => onEnabledOnCreate(),
            _ when this == EnabledByOwner => onEnabledByOwner(),
            _ when this == DisabledByDefault => onDisabledByDefault(),
            _ when this == DisabledByOwner => onDisabledByOwner(),
            _ when this == DisabledByCollaborator => onDisabledByCollaborator(),
            _ when this == PendingRemovalByCollaborator => onPendingRemovalByCollaborator(),
            _ when this == PendingStartRemovalByCollaborator => onPendingStartRemovalByCollaborator(),
            _ when this == PendingRemovalByOwner => onPendingRemovalByOwner(),
            _ when this == PendingStartRemovalByOwner => onPendingStartRemovalByOwner(),
            _ when this == FailedRemovalByCollaborator => onFailedRemovalByCollaborator(),
            _ when this == FailedRemovalByOwner => onFailedRemovalByOwner(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabledOnCreate,
        Action onEnabledByOwner,
        Action onDisabledByDefault,
        Action onDisabledByOwner,
        Action onDisabledByCollaborator,
        Action onPendingRemovalByCollaborator,
        Action onPendingStartRemovalByCollaborator,
        Action onPendingRemovalByOwner,
        Action onPendingStartRemovalByOwner,
        Action onFailedRemovalByCollaborator,
        Action onFailedRemovalByOwner,
        Action<string> otherwise)
    {
        if (this == EnabledOnCreate) onEnabledOnCreate();
        else if (this == EnabledByOwner) onEnabledByOwner();
        else if (this == DisabledByDefault) onDisabledByDefault();
        else if (this == DisabledByOwner) onDisabledByOwner();
        else if (this == DisabledByCollaborator) onDisabledByCollaborator();
        else if (this == PendingRemovalByCollaborator) onPendingRemovalByCollaborator();
        else if (this == PendingStartRemovalByCollaborator) onPendingStartRemovalByCollaborator();
        else if (this == PendingRemovalByOwner) onPendingRemovalByOwner();
        else if (this == PendingStartRemovalByOwner) onPendingStartRemovalByOwner();
        else if (this == FailedRemovalByCollaborator) onFailedRemovalByCollaborator();
        else if (this == FailedRemovalByOwner) onFailedRemovalByOwner();
        else otherwise(Value);
    }
}
