using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Enums;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant")]
    public class EnrollmentsController : Controller
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly IStudentService _studentService;
        private readonly IAcademicProgramService _programService;
        private readonly IAcademicYearService _academicYearService;

        public EnrollmentsController(
            IEnrollmentService enrollmentService,
            IStudentService studentService,
            IAcademicProgramService programService,
            IAcademicYearService academicYearService)
        {
            _enrollmentService = enrollmentService;
            _studentService = studentService;
            _programService = programService;
            _academicYearService = academicYearService;
        }

        public async Task<IActionResult> Index()
        {
            var enrollments = await _enrollmentService.GetAllAsync();
            return View(enrollments);
        }

        public async Task<IActionResult> Create()
        {
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            await LoadViewBagsAsync();
            return PartialView(new CreateEnrollmentDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEnrollmentDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return PartialView(model);
            }
            await _enrollmentService.AddAsync(model);
            return Json(new { success = true, message = "Enrollment created successfully" });
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var enrollment = await _enrollmentService.GetByIdAsync(id);
            if (enrollment == null) return NotFound();
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            await LoadViewBagsAsync();
            return PartialView(enrollment);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EnrollmentDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return PartialView(model);
            }
            await _enrollmentService.UpdateAsync(model);
            return Json(new { success = true, message = "Enrollment updated successfully" });
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _enrollmentService.DeleteAsync(id);
            TempData["Success"] = "Enrollment deleted";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadViewBagsAsync()
        {
            ViewBag.Students = (await _studentService.GetAllAsync())
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.FullName });
            ViewBag.Programs = (await _programService.GetAllAsync())
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = $"{p.Name} ({p.Code})" });
            ViewBag.AcademicYears = (await _academicYearService.GetAllAsync())
                .Select(y => new SelectListItem { Value = y.Id.ToString(), Text = y.Name });
        }
    }
}
