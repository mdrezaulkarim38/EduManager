using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Enums;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant")]
    public class CourseEnrollmentsController : Controller
    {
        private readonly ICourseEnrollmentService _courseEnrollmentService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICourseService _courseService;
        private readonly IAcademicTermService _termService;

        public CourseEnrollmentsController(
            ICourseEnrollmentService courseEnrollmentService,
            IEnrollmentService enrollmentService,
            ICourseService courseService,
            IAcademicTermService termService)
        {
            _courseEnrollmentService = courseEnrollmentService;
            _enrollmentService = enrollmentService;
            _courseService = courseService;
            _termService = termService;
        }

        public async Task<IActionResult> Index()
        {
            var records = await _courseEnrollmentService.GetAllAsync();
            return View(records);
        }

        public async Task<IActionResult> Create()
        {
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            await LoadViewBagsAsync();
            return PartialView(new CreateCourseEnrollmentDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCourseEnrollmentDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return PartialView(model);
            }
            await _courseEnrollmentService.AddAsync(model);
            return Json(new { success = true, message = "Course enrolled successfully" });
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(Guid id, EnrollmentStatus status)
        {
            await _courseEnrollmentService.UpdateStatusAsync(id, status);
            TempData["Success"] = "Course enrollment status updated";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _courseEnrollmentService.DeleteAsync(id);
            TempData["Success"] = "Course enrollment removed";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadViewBagsAsync()
        {
            ViewBag.Enrollments = (await _enrollmentService.GetAllAsync())
                .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = $"{e.StudentName} - {e.ProgramName}" });
            ViewBag.Courses = (await _courseService.GetAllAsync())
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = $"{c.Code} - {c.Name}" });
            ViewBag.Terms = (await _termService.GetAllAsync())
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name });
        }
    }
}
