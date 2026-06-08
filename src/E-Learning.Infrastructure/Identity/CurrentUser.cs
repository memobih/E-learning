using E_Learning.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace E_Learning.Infrastructure.Identity;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? Id
    {
        get
        {
            var headerValue = _httpContextAccessor.HttpContext?.Request.Headers["X-User-Id"].FirstOrDefault();
            return Guid.TryParse(headerValue, out var id) ? id : null;
        }
    }

    public string? Role => _httpContextAccessor.HttpContext?.Request.Headers["X-User-Role"].FirstOrDefault();
}
