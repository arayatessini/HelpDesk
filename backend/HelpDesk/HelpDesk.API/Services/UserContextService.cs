using HelpDesk.API.Interfaces;

namespace HelpDesk.API.Services
{
    public class UserContextService : IUserContextService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContextService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid GetCurrentUserId()
        {
            var value = _httpContextAccessor
                .HttpContext?
                .Request
                .Headers["X-User"]
                .FirstOrDefault();

            if (!Guid.TryParse(value, out var userId))
                throw new UnauthorizedAccessException();

            return userId;
        }
    }
}
