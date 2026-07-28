using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "Teacher", "OfficeAssistant")]
    public class AttendanceController : Controller
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        public async Task<IActionResult> Index()
        {
            var records = await _attendanceService.GetAllAsync();
            return View(records);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAttendanceDto model)
        {
            if (!ModelState.IsValid) return View(model);
            await _attendanceService.CreateAsync(model);
            TempData["Success"] = "Attendance recorded";
            return RedirectToAction(nameof(Index));
        }
    }
}
