namespace Cornerstack.Application.Abstractions;

/// <summary>A request handled by exactly one handler. No MediatR: handlers are plain classes.</summary>
public interface IHandler<in TRequest, TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken ct = default);
}
