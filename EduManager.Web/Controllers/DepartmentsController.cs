using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant")]
    public class DepartmentsController : Controller
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        public async Task<IActionResult> Index()
        {
            var departments = await _departmentService.GetAllAsync();
            return View(departments);
        }

        public IActionResult Create()
        {
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Create(DepartmentDto model)
        {
            if (!ModelState.IsValid) return PartialView(model);
            await _departmentService.AddAsync(model);
            return Json(new { success = true, message = "Department created successfully" });
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var department = await _departmentService.GetByIdAsync(id);
            if (department == null) return NotFound();
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            return PartialView(department);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(DepartmentDto model)
        {
            if (!ModelState.IsValid) return PartialView(model);
            await _departmentService.UpdateAsync(model);
            return Json(new { success = true, message = "Department updated successfully" });
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _departmentService.DeleteAsync(id);
            TempData["Success"] = "Department deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}
