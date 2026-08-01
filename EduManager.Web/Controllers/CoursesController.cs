using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant")]
    public class CoursesController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IDepartmentService _departmentService;
        private readonly IAcademicProgramService _programService;

        public CoursesController(ICourseService courseService, IDepartmentService departmentService, IAcademicProgramService programService)
        {
            _courseService = courseService;
            _departmentService = departmentService;
            _programService = programService;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseService.GetAllAsync();
            return View(courses);
        }

        public async Task<IActionResult> Create()
        {
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            ViewBag.Departments = await GetDepartmentSelectListAsync();
            ViewBag.Programs = await GetProgramSelectListAsync();
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CourseDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = await GetDepartmentSelectListAsync();
                ViewBag.Programs = await GetProgramSelectListAsync();
                return PartialView(model);
            }
            await _courseService.AddAsync(model);
            return Json(new { success = true, message = "Course created successfully" });
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null) return NotFound();
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            ViewBag.Departments = await GetDepartmentSelectListAsync();
            ViewBag.Programs = await GetProgramSelectListAsync();
            return PartialView(course);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CourseDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = await GetDepartmentSelectListAsync();
                ViewBag.Programs = await GetProgramSelectListAsync();
                return PartialView(model);
            }
            await _courseService.UpdateAsync(model);
            return Json(new { success = true, message = "Course updated successfully" });
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _courseService.DeleteAsync(id);
            TempData["Success"] = "Course deleted";
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetDepartmentSelectListAsync()
        {
            var departments = await _departmentService.GetAllAsync();
            return departments.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = $"{d.Name} ({d.Code})"
            }).ToList();
        }

        private async Task<List<SelectListItem>> GetProgramSelectListAsync()
        {
            var programs = await _programService.GetAllAsync();
            return programs.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Name} ({p.Code})"
            }).ToList();
        }
    }
}
