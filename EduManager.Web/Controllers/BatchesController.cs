using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant")]
    public class BatchesController : Controller
    {
        private readonly IBatchService _batchService;
        private readonly ITeacherService _teacherService;
        private readonly ISubjectService _subjectService;
        private readonly IAcademicYearService _academicYearService;

        public BatchesController(
            IBatchService batchService,
            ITeacherService teacherService,
            ISubjectService subjectService,
            IAcademicYearService academicYearService)
        {
            _batchService = batchService;
            _teacherService = teacherService;
            _subjectService = subjectService;
            _academicYearService = academicYearService;
        }

        public async Task<IActionResult> Index()
        {
            var batches = await _batchService.GetAllAsync();
            return View(batches);
        }

        public async Task<IActionResult> Create()
        {
            await LoadViewBagsAsync();
            return View(new CreateBatchDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBatchDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _batchService.AddAsync(model);
            TempData["Success"] = "Batch created successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var batch = await _batchService.GetByIdAsync(id);
            if (batch == null) return NotFound();
            await LoadViewBagsAsync();
            return View(batch);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BatchDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _batchService.UpdateAsync(model);
            TempData["Success"] = "Batch updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _batchService.DeleteAsync(id);
            TempData["Success"] = "Batch deleted";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadViewBagsAsync()
        {
            ViewBag.Teachers = (await _teacherService.GetAllAsync())
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.FullName });
            ViewBag.Subjects = (await _subjectService.GetAllAsync())
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });
            ViewBag.AcademicYears = (await _academicYearService.GetAllAsync())
                .Select(y => new SelectListItem { Value = y.Id.ToString(), Text = y.Name });
        }
    }
}
