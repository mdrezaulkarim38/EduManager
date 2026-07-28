using Microsoft.AspNetCore.Http;

namespace EduManager.Infrastructure.Auth
{
    public class SessionManager
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionManager(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void SetUserSession(UserSession session)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null) return;

            httpContext.Session.SetString("UserId", session.UserId.ToString());
            httpContext.Session.SetString("FullName", session.FullName);
            httpContext.Session.SetString("Email", session.Email);
            httpContext.Session.SetString("Role", session.Role);
        }

        public UserSession? GetUserSession()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null) return null;

            var userIdStr = httpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr)) return null;

            if (!Guid.TryParse(userIdStr, out var userId)) return null;

            return new UserSession
            {
                UserId = userId,
                FullName = httpContext.Session.GetString("FullName") ?? "",
                Email = httpContext.Session.GetString("Email") ?? "",
                Role = httpContext.Session.GetString("Role") ?? ""
            };
        }

        public void ClearSession()
        {
            _httpContextAccessor.HttpContext?.Session.Clear();
        }

        public bool IsLoggedIn => GetUserSession() != null;
    }
}
