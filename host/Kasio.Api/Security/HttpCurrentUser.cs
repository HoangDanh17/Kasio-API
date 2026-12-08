using System.Security.Claims;
using Kasio.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Kasio.Api.Security;

public sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid? UserId
    {
        get
        {
            var user = httpContextAccessor.HttpContext?.User;

            if (user is null)
                return null;

            var sub = user.FindFirstValue("sub")
                      ?? user.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(sub, out var id) ? id : null;
        }
    }
}
