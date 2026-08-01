using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "Teacher", "OfficeAssistant")]
    public class ClassRoutinesController : Controller
    {
        private readonly IClassRoutineService _routineService;
        private readonly IClassService _classService;
        private readonly ISubjectService _subjectService;
        private readonly ITeacherService _teacherService;

        public ClassRoutinesController(
            IClassRoutineService routineService,
            IClassService classService,
            ISubjectService subjectService,
            ITeacherService teacherService)
        {
            _routineService = routineService;
            _classService = classService;
            _subjectService = subjectService;
            _teacherService = teacherService;
        }

        public async Task<IActionResult> Index(Guid? classId)
        {
            ViewBag.Classes = (await _classService.GetAllAsync())
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });

            if (classId.HasValue)
            {
                ViewBag.SelectedClassId = classId.Value;
                return View(await _routineService.GetByClassAsync(classId.Value));
            }
            return View(await _routineService.GetAllAsync());
        }

        public async Task<IActionResult> Create()
        {
            await LoadViewBagsAsync();
            return View(new CreateClassRoutineDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateClassRoutineDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _routineService.AddAsync(model);
            TempData["Success"] = "Class routine added successfully";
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
        public async Task<IActionResult> Edit(ClassRoutineDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _routineService.UpdateAsync(model);
            TempData["Success"] = "Class routine updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _routineService.DeleteAsync(id);
            TempData["Success"] = "Class routine entry deleted";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadViewBagsAsync()
        {
            ViewBag.Classes = (await _classService.GetAllAsync())
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
            ViewBag.Subjects = (await _subjectService.GetAllAsync())
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });
            ViewBag.Teachers = (await _teacherService.GetAllAsync())
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.FullName });
        }
    }
}
