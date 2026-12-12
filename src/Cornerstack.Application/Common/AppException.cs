namespace Cornerstack.Application.Common;

public enum ErrorKind { Validation, Unauthorized, Conflict }

/// <summary>Expected, user-facing failures. The API maps these to ProblemDetails responses.</summary>
public sealed class AppException(ErrorKind kind, string message) : Exception(message)
{
    public ErrorKind Kind { get; } = kind;
}
