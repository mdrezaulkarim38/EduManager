using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant")]
    public class BatchRoutinesController : Controller
    {
        private readonly IBatchRoutineService _routineService;
        private readonly IBatchService _batchService;
        private readonly ISubjectService _subjectService;
        private readonly ITeacherService _teacherService;

        public BatchRoutinesController(
            IBatchRoutineService routineService,
            IBatchService batchService,
            ISubjectService subjectService,
            ITeacherService teacherService)
        {
            _routineService = routineService;
            _batchService = batchService;
            _subjectService = subjectService;
            _teacherService = teacherService;
        }

        public async Task<IActionResult> Index()
        {
            var routines = await _routineService.GetAllAsync();
            return View(routines);
        }

        public async Task<IActionResult> Create()
        {
            await LoadViewBagsAsync();
            return View(new CreateBatchRoutineDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBatchRoutineDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _routineService.AddAsync(model);
            TempData["Success"] = "Routine created successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var all = await _routineService.GetAllAsync();
            var routine = all.FirstOrDefault(r => r.Id == id);
            if (routine == null) return NotFound();
            await LoadViewBagsAsync();
            return View(routine);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BatchRoutineDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _routineService.UpdateAsync(model);
            TempData["Success"] = "Routine updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _routineService.DeleteAsync(id);
            TempData["Success"] = "Routine deleted";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadViewBagsAsync()
        {
            ViewBag.Batches = (await _batchService.GetAllAsync())
                .Select(b => new SelectListItem { Value = b.Id.ToString(), Text = b.Name });
            ViewBag.Subjects = (await _subjectService.GetAllAsync())
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });
            ViewBag.Teachers = (await _teacherService.GetAllAsync())
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.FullName });
        }
    }
}
