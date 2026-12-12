using Cornerstack.Application.Abstractions;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Cornerstack.Api;

public sealed class HttpUserContext(IHttpContextAccessor accessor) : IUserContext
{
    public Guid UserId =>
        Guid.TryParse(accessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id)
            ? id
            : throw new InvalidOperationException("No authenticated user.");
}
