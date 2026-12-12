using Cornerstack.Application.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Cornerstack.Api;

/// <summary>Maps expected application errors to ProblemDetails. Anything else falls through to a generic 500.</summary>
public sealed class AppExceptionHandler(IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            AppException { Kind: ErrorKind.Validation } => (StatusCodes.Status400BadRequest, "Validation failed"),
            AppException { Kind: ErrorKind.Unauthorized } => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            AppException { Kind: ErrorKind.Conflict } => (StatusCodes.Status409Conflict, "Conflict"),
            ArgumentException => (StatusCodes.Status400BadRequest, "Validation failed"),
            _ => (0, ""),
        };
        if (status == 0) return false;

        ctx.Response.StatusCode = status;
        return await problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx,
            Exception = ex,
            ProblemDetails = new ProblemDetails { Status = status, Title = title, Detail = ex.Message },
        });
    }
}
