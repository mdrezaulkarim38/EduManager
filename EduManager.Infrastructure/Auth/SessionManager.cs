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
            if (session.InstitutionId.HasValue)
                httpContext.Session.SetString("InstitutionId", session.InstitutionId.Value.ToString());
        }

        public UserSession? GetUserSession()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null) return null;

            var userIdStr = httpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr)) return null;

            if (!Guid.TryParse(userIdStr, out var userId)) return null;

            Guid? institutionId = null;
            var institutionIdStr = httpContext.Session.GetString("InstitutionId");
            if (!string.IsNullOrEmpty(institutionIdStr) && Guid.TryParse(institutionIdStr, out var parsedInstitutionId))
                institutionId = parsedInstitutionId;

            return new UserSession
            {
                UserId = userId,
                FullName = httpContext.Session.GetString("FullName") ?? "",
                Email = httpContext.Session.GetString("Email") ?? "",
                Role = httpContext.Session.GetString("Role") ?? "",
                InstitutionId = institutionId
            };
        }

        public void ClearSession()
        {
            _httpContextAccessor.HttpContext?.Session.Clear();
        }

        public bool IsLoggedIn => GetUserSession() != null;
    }
}
