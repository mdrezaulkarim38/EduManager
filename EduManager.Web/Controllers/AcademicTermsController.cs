using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Enums;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant")]
    public class AcademicTermsController : Controller
    {
        private readonly IAcademicTermService _termService;
        private readonly IAcademicYearService _academicYearService;

        public AcademicTermsController(IAcademicTermService termService, IAcademicYearService academicYearService)
        {
            _termService = termService;
            _academicYearService = academicYearService;
        }

        public async Task<IActionResult> Index()
        {
            var terms = await _termService.GetAllAsync();
            return View(terms);
        }

        public async Task<IActionResult> Create()
        {
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            ViewBag.AcademicYears = await GetAcademicYearSelectListAsync();
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AcademicTermDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AcademicYears = await GetAcademicYearSelectListAsync();
                return PartialView(model);
            }
            await _termService.AddAsync(model);
            return Json(new { success = true, message = "Academic term created successfully" });
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var term = await _termService.GetByIdAsync(id);
            if (term == null) return NotFound();
            if (!IsAjaxRequest()) return RedirectToAction(nameof(Index));
            ViewBag.AcademicYears = await GetAcademicYearSelectListAsync();
            return PartialView(term);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AcademicTermDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AcademicYears = await GetAcademicYearSelectListAsync();
                return PartialView(model);
            }
            await _termService.UpdateAsync(model);
            return Json(new { success = true, message = "Academic term updated successfully" });
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        [HttpPost]
        public async Task<IActionResult> SetCurrent(Guid id)
        {
            await _termService.SetCurrentAsync(id);
            TempData["Success"] = "Academic term set as current";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _termService.DeleteAsync(id);
            TempData["Success"] = "Academic term deleted";
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetAcademicYearSelectListAsync()
        {
            var years = await _academicYearService.GetAllAsync();
            return years.Select(y => new SelectListItem
            {
                Value = y.Id.ToString(),
                Text = y.Name
            }).ToList();
        }
    }
}
