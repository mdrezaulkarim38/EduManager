using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Enums;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant")]
    public class ProgramsController : Controller
    {
        private readonly IAcademicProgramService _programService;
        private readonly IDepartmentService _departmentService;

        public ProgramsController(IAcademicProgramService programService, IDepartmentService departmentService)
        {
            _programService = programService;
            _departmentService = departmentService;
        }

        public async Task<IActionResult> Index()
        {
            var programs = await _programService.GetAllAsync();
            return View(programs);
        }

        public async Task<IActionResult> Create()
        {
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            ViewBag.Departments = await GetDepartmentSelectListAsync();
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AcademicProgramDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = await GetDepartmentSelectListAsync();
                return PartialView(model);
            }
            await _programService.AddAsync(model);
            return Json(new { success = true, message = "Program created successfully" });
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var program = await _programService.GetByIdAsync(id);
            if (program == null) return NotFound();
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            ViewBag.Departments = await GetDepartmentSelectListAsync();
            return PartialView(program);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AcademicProgramDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = await GetDepartmentSelectListAsync();
                return PartialView(model);
            }
            await _programService.UpdateAsync(model);
            return Json(new { success = true, message = "Program updated successfully" });
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _programService.DeleteAsync(id);
            TempData["Success"] = "Program deleted";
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
    }
}
