using System.Security.Claims;
using CantinaOnline.Application.Interfaces;

namespace CantinaOnline.API.Services;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

    public Guid? Id
    {
        get
        {
            var user = _accessor.HttpContext?.User;
            var sub = user?.FindFirst("sub")?.Value
                ?? user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return Guid.TryParse(sub, out var id) ? id : null;
        }
    }
}