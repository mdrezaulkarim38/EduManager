using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant", "Teacher")]
    public class GuardiansController : Controller
    {
        private readonly IGuardianService _guardianService;
        private readonly IStudentService _studentService;

        public GuardiansController(IGuardianService guardianService, IStudentService studentService)
        {
            _guardianService = guardianService;
            _studentService = studentService;
        }

        public async Task<IActionResult> Index()
        {
            var guardians = await _guardianService.GetAllAsync();
            return View(guardians);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Students = await GetStudentSelectListAsync();
            return View(new GuardianDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(GuardianDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Students = await GetStudentSelectListAsync();
                return View(model);
            }
            await _guardianService.AddAsync(model);
            TempData["Success"] = "Guardian added successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var all = await _guardianService.GetAllAsync();
            var guardian = all.FirstOrDefault(g => g.Id == id);
            if (guardian == null) return NotFound();
            ViewBag.Students = await GetStudentSelectListAsync();
            return View(guardian);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(GuardianDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Students = await GetStudentSelectListAsync();
                return View(model);
            }
            await _guardianService.UpdateAsync(model);
            TempData["Success"] = "Guardian updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _guardianService.DeleteAsync(id);
            TempData["Success"] = "Guardian deleted";
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetStudentSelectListAsync()
        {
            var students = await _studentService.GetAllAsync();
            return students.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.FullName
            }).ToList();
        }
    }
}
