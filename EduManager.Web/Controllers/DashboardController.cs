using EduManager.Infrastructure.Auth;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize]
    public class DashboardController : Controller
    {
        private readonly SessionManager _sessionManager;

        public DashboardController(SessionManager sessionManager)
        {
            _sessionManager = sessionManager;
        }

        public IActionResult Index()
        {
            var user = _sessionManager.GetUserSession();
            ViewBag.UserName = user?.FullName;
            ViewBag.UserRole = user?.Role;
            return View();
        }
    }
}
