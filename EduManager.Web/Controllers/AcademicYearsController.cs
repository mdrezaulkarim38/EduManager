using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin")]
    public class AcademicYearsController : Controller
    {
        private readonly IAcademicYearService _academicYearService;

        public AcademicYearsController(IAcademicYearService academicYearService)
        {
            _academicYearService = academicYearService;
        }

        public async Task<IActionResult> Index()
        {
            var years = await _academicYearService.GetAllAsync();
            return View(years);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AcademicYearDto model)
        {
            if (!ModelState.IsValid) return View(model);
            await _academicYearService.AddAsync(model);
            TempData["Success"] = "Academic year created successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var year = await _academicYearService.GetByIdAsync(id);
            if (year == null) return NotFound();
            return View(year);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AcademicYearDto model)
        {
            if (!ModelState.IsValid) return View(model);
            await _academicYearService.UpdateAsync(model);
            TempData["Success"] = "Academic year updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> SetCurrent(Guid id)
        {
            await _academicYearService.SetCurrentAsync(id);
            TempData["Success"] = "Academic year set as current";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _academicYearService.DeleteAsync(id);
            TempData["Success"] = "Academic year deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}
