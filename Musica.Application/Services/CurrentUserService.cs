using Microsoft.AspNetCore.Http;
using Musica.Application.Interfaces.UserInterface;
using System.Security.Claims;

namespace Musica.Application.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public string? UserId => _httpContextAccessor.HttpContext.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public string? Username => _httpContextAccessor.HttpContext.User?.FindFirst(ClaimTypes.Name)?.Value;
    }
}
