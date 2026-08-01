using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "Accountant")]
    public class GradingSchemesController : Controller
    {
        private readonly IGradingSchemeService _gradingSchemeService;

        public GradingSchemesController(IGradingSchemeService gradingSchemeService)
        {
            _gradingSchemeService = gradingSchemeService;
        }

        public async Task<IActionResult> Index()
        {
            var schemes = await _gradingSchemeService.GetAllAsync();
            return View(schemes);
        }

        public IActionResult Create()
        {
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Create(GradingSchemeDto model)
        {
            if (!ModelState.IsValid) return PartialView(model);
            await _gradingSchemeService.AddAsync(model);
            return Json(new { success = true, message = "Grading scheme created successfully" });
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var scheme = await _gradingSchemeService.GetByIdAsync(id);
            if (scheme == null) return NotFound();
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            return PartialView(scheme);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(GradingSchemeDto model)
        {
            if (!ModelState.IsValid) return PartialView(model);
            await _gradingSchemeService.UpdateAsync(model);
            return Json(new { success = true, message = "Grading scheme updated successfully" });
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _gradingSchemeService.DeleteAsync(id);
            TempData["Success"] = "Grading scheme deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}
