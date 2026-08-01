using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Infrastructure.Auth;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "Teacher")]
    public class AssignmentsController : Controller
    {
        private readonly IAssignmentService _assignmentService;
        private readonly IAssignmentSubmissionService _submissionService;
        private readonly IClassService _classService;
        private readonly ISubjectService _subjectService;
        private readonly ITeacherService _teacherService;
        private readonly SessionManager _sessionManager;

        public AssignmentsController(
            IAssignmentService assignmentService,
            IAssignmentSubmissionService submissionService,
            IClassService classService,
            ISubjectService subjectService,
            ITeacherService teacherService,
            SessionManager sessionManager)
        {
            _assignmentService = assignmentService;
            _submissionService = submissionService;
            _classService = classService;
            _subjectService = subjectService;
            _teacherService = teacherService;
            _sessionManager = sessionManager;
        }

        public async Task<IActionResult> Index()
        {
            var assignments = await _assignmentService.GetAllAsync();
            return View(assignments);
        }

        public async Task<IActionResult> Create()
        {
            await LoadViewBagsAsync();
            var teacher = await GetCurrentTeacherAsync();
            var model = new CreateAssignmentDto();
            if (teacher != null) model.TeacherId = teacher.Id;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAssignmentDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _assignmentService.AddAsync(model);
            TempData["Success"] = "Assignment created successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var assignment = await _assignmentService.GetByIdAsync(id);
            if (assignment == null) return NotFound();
            await LoadViewBagsAsync();
            return View(assignment);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AssignmentDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _assignmentService.UpdateAsync(model);
            TempData["Success"] = "Assignment updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _assignmentService.DeleteAsync(id);
            TempData["Success"] = "Assignment deleted";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Submissions(Guid assignmentId)
        {
            var submissions = await _submissionService.GetByAssignmentAsync(assignmentId);
            ViewBag.AssignmentTitle = (await _assignmentService.GetByIdAsync(assignmentId))?.Title;
            return View(submissions);
        }

        [HttpPost]
        public async Task<IActionResult> Grade(GradeSubmissionDto model)
        {
            await _submissionService.GradeAsync(model);
            TempData["Success"] = "Submission graded";
            return RedirectToAction(nameof(Index));
        }

        private async Task<TeacherDto?> GetCurrentTeacherAsync()
        {
            var user = _sessionManager.GetUserSession();
            if (user == null) return null;
            return await _teacherService.GetByUserIdAsync(user.UserId);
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
