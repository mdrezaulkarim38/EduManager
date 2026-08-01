using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Infrastructure.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly SessionManager _sessionManager;

        public AuthController(IAuthService authService, SessionManager sessionManager)
        {
            _authService = authService;
            _sessionManager = sessionManager;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (_sessionManager.IsLoggedIn)
                return RedirectToAction("Index", "Dashboard");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _authService.LoginAsync(model);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View(model);
            }

            _sessionManager.SetUserSession(new UserSession
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.ToString(),
                InstitutionId = user.InstitutionId
            });

            if (user.Role == EduManager.Domain.Enums.UserRole.SystemAdmin)
                return RedirectToAction("Index", "SystemAdmin");

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (!ModelState.IsValid) return View(model);

            if (model.Role == EduManager.Domain.Enums.UserRole.SystemAdmin || model.Role == EduManager.Domain.Enums.UserRole.Admin)
            {
                ModelState.AddModelError("", "Admin accounts are created by the System Administrator.");
                return View(model);
            }

            var result = await _authService.CreateUserAsync(model, null);
            if (!result)
            {
                ModelState.AddModelError("", "Email already registered");
                return View(model);
            }

            TempData["Success"] = "Registration successful. Please login.";
            return RedirectToAction("Login");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            _sessionManager.ClearSession();
            return RedirectToAction("Index", "Home");
        }
    }
}
