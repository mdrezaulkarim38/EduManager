using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "Teacher", "OfficeAssistant")]
    public class ResultsController : Controller
    {
        private readonly IResultService _resultService;
        private readonly IExamService _examService;
        private readonly IStudentService _studentService;

        public ResultsController(IResultService resultService, IExamService examService, IStudentService studentService)
        {
            _resultService = resultService;
            _examService = examService;
            _studentService = studentService;
        }

        public async Task<IActionResult> Index(Guid? examId)
        {
            ViewBag.Exams = (await _examService.GetAllAsync())
                .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = $"{e.Title} ({e.ExamDate:yyyy-MM-dd})" });

            if (examId.HasValue)
            {
                ViewBag.SelectedExamId = examId.Value;
                return View(await _resultService.GetByExamAsync(examId.Value));
            }
            return View(await _resultService.GetAllAsync());
        }

        public async Task<IActionResult> Create()
        {
            await LoadViewBagsAsync();
            return View(new CreateResultDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateResultDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _resultService.AddAsync(model);
            TempData["Success"] = "Result recorded successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var all = await _resultService.GetAllAsync();
            var result = all.FirstOrDefault(r => r.Id == id);
            if (result == null) return NotFound();
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ResultDto model)
        {
            if (!ModelState.IsValid) return View(model);
            await _resultService.UpdateAsync(model);
            TempData["Success"] = "Result updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _resultService.DeleteAsync(id);
            TempData["Success"] = "Result deleted";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Publish(Guid examId)
        {
            await _resultService.PublishAsync(examId);
            TempData["Success"] = "Results published for the exam";
            return RedirectToAction(nameof(Index), new { examId });
        }

        private async Task LoadViewBagsAsync()
        {
            ViewBag.Students = (await _studentService.GetAllAsync())
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.FullName });
            ViewBag.Exams = (await _examService.GetAllAsync())
                .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Title });
        }
    }
}
