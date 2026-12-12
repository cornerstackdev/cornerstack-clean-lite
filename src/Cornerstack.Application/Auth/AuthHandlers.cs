using Cornerstack.Application.Abstractions;
using Cornerstack.Application.Common;
using Cornerstack.Domain.Users;

namespace Cornerstack.Application.Auth;

public sealed record RegisterCommand(string Email, string Password);
public sealed record LoginCommand(string Email, string Password);
public sealed record AuthResponse(string AccessToken, DateTime AccessTokenExpiresUtc);

public sealed class RegisterHandler(IUserRepository users, IPasswordHasher hasher, ITokenService tokens, TimeProvider clock)
    : IHandler<RegisterCommand, AuthResponse>
{
    public async Task<AuthResponse> HandleAsync(RegisterCommand request, CancellationToken ct = default)
    {
        var email = request.Email?.Trim() ?? "";
        if (email.Length is < 3 or > 254 || !email.Contains('@'))
            throw new AppException(ErrorKind.Validation, "A valid email is required.");
        if (request.Password is null || request.Password.Length < 8 || request.Password.Length > 128)
            throw new AppException(ErrorKind.Validation, "Password must be 8 to 128 characters.");
        if (await users.FindByEmailAsync(User.Normalize(email), ct) is not null)
            throw new AppException(ErrorKind.Conflict, "An account with this email already exists.");

        var user = User.Create(email, hasher.Hash(request.Password), clock.GetUtcNow().UtcDateTime);
        await users.AddAsync(user, ct);
        return new AuthResponse(tokens.CreateAccessToken(user, out var expires), expires);
    }
}

public sealed class LoginHandler(IUserRepository users, IPasswordHasher hasher, ITokenService tokens)
    : IHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> HandleAsync(LoginCommand request, CancellationToken ct = default)
    {
        // Same message for unknown email and wrong password, so the API does not reveal which accounts exist.
        var user = string.IsNullOrWhiteSpace(request.Email) ? null : await users.FindByEmailAsync(User.Normalize(request.Email), ct);
        if (user is null || string.IsNullOrEmpty(request.Password) || !hasher.Verify(user.PasswordHash, request.Password))
            throw new AppException(ErrorKind.Unauthorized, "Invalid email or password.");
        return new AuthResponse(tokens.CreateAccessToken(user, out var expires), expires);
    }
}
