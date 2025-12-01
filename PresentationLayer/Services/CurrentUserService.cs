using BusinessLogicLayer.Interfaces.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace PresentationLayer.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        public int UserId { get; private set; } = 0;
        public bool IsAuthenticated { get; private set; } = false;
        public string PositionName { get; private set; } = string.Empty;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            var user = httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated == true)
            {
                var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(id, out var userId))
                {
                    UserId = userId;
                    IsAuthenticated = true;
                }

                PositionName = user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            }
        }
    }
}
