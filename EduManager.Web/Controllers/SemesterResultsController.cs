using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "Teacher")]
    public class SemesterResultsController : Controller
    {
        private readonly ISemesterResultService _resultService;
        private readonly IStudentService _studentService;
        private readonly ICourseService _courseService;
        private readonly IAcademicTermService _termService;

        public SemesterResultsController(
            ISemesterResultService resultService,
            IStudentService studentService,
            ICourseService courseService,
            IAcademicTermService termService)
        {
            _resultService = resultService;
            _studentService = studentService;
            _courseService = courseService;
            _termService = termService;
        }

        public async Task<IActionResult> Index(Guid? termId)
        {
            if (termId.HasValue)
            {
                var results = await _resultService.GetByTermAsync(termId.Value);
                ViewBag.SelectedTermId = termId.Value;
                return View(results);
            }
            var all = await _resultService.GetAllAsync();
            return View(all);
        }

        public async Task<IActionResult> Create()
        {
            await LoadViewBagsAsync();
            return View(new CreateSemesterResultDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSemesterResultDto model)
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
        public async Task<IActionResult> Edit(SemesterResultDto model)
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
        public async Task<IActionResult> Publish(Guid termId)
        {
            await _resultService.PublishAsync(termId);
            TempData["Success"] = "Results published for the term";
            return RedirectToAction(nameof(Index), new { termId });
        }

        public async Task<IActionResult> Transcript(Guid studentId)
        {
            var transcript = await _resultService.GetTranscriptAsync(studentId);
            if (string.IsNullOrEmpty(transcript.StudentName)) return NotFound();
            return View(transcript);
        }

        public async Task<IActionResult> Student()
        {
            var terms = await _termService.GetAllAsync();
            ViewBag.Terms = terms.Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name }).ToList();
            var results = await _resultService.GetAllAsync();
            return View(results);
        }

        private async Task LoadViewBagsAsync()
        {
            ViewBag.Students = (await _studentService.GetAllAsync())
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.FullName });
            ViewBag.Courses = (await _courseService.GetAllAsync())
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = $"{c.Code} - {c.Name}" });
            ViewBag.Terms = (await _termService.GetAllAsync())
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name });
        }
    }
}
