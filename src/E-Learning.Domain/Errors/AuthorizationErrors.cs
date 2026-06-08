using E_Learning.Domain.Shared;

namespace E_Learning.Domain.Errors;

public static class AuthorizationErrors
{
    public static readonly Error MissingRole = new(
        "401",
        "X-User-Role header is required.",
        ErrorType.Unauthorized);

    public static Error Forbidden(string role, IEnumerable<string> allowedRoles) => new(
        "403",
        $"Role '{role}' is not authorized to perform this action. Allowed roles: {string.Join(", ", allowedRoles)}.",
        ErrorType.Forbidden);
}
