using EduManager.Application.Interfaces.Services;
using EduManager.Infrastructure.Auth;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize]
    public class DashboardController : Controller
    {
        private readonly SessionManager _sessionManager;
        private readonly IDashboardService _dashboardService;

        public DashboardController(SessionManager sessionManager, IDashboardService dashboardService)
        {
            _sessionManager = sessionManager;
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var user = _sessionManager.GetUserSession();
            ViewBag.UserName = user?.FullName;
            ViewBag.UserRole = user?.Role;
            var stats = await _dashboardService.GetStatsAsync();
            return View(stats);
        }
    }
}
