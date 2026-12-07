using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloud9.Core.ErrorResponse;
using AmazonCloud9.Core.Models;

namespace AmazonCloud9.Errors;

public sealed class DeleteEnvironmentMembershipError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteEnvironmentMembershipError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteEnvironmentMembershipError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteEnvironmentMembershipError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteEnvironmentMembershipError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteEnvironmentMembershipError)} holds no value.");
    }

    private static Task<DeleteEnvironmentMembershipError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteEnvironmentMembershipError> Response { get; } = new(Create);
}
