using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "Teacher", "OfficeAssistant")]
    public class ExamsController : Controller
    {
        private readonly IExamService _examService;
        private readonly IClassService _classService;
        private readonly ISubjectService _subjectService;

        public ExamsController(IExamService examService, IClassService classService, ISubjectService subjectService)
        {
            _examService = examService;
            _classService = classService;
            _subjectService = subjectService;
        }

        public async Task<IActionResult> Index()
        {
            var exams = await _examService.GetAllAsync();
            return View(exams);
        }

        public async Task<IActionResult> Create()
        {
            await LoadViewBagsAsync();
            return View(new CreateExamDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateExamDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _examService.AddAsync(model);
            TempData["Success"] = "Exam created successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var exam = await _examService.GetByIdAsync(id);
            if (exam == null) return NotFound();
            await LoadViewBagsAsync();
            return View(exam);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ExamDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _examService.UpdateAsync(model);
            TempData["Success"] = "Exam updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _examService.DeleteAsync(id);
            TempData["Success"] = "Exam deleted";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadViewBagsAsync()
        {
            ViewBag.Classes = (await _classService.GetAllAsync())
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
            ViewBag.Subjects = (await _subjectService.GetAllAsync())
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });
        }
    }
}
