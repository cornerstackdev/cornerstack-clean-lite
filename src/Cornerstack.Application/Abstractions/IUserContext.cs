namespace Cornerstack.Application.Abstractions;

/// <summary>The authenticated caller. Throws if there is none, so a missing auth check fails loudly instead of leaking data.</summary>
public interface IUserContext
{
    Guid UserId { get; }
}
