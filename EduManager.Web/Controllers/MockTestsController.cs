using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "Teacher", "OfficeAssistant")]
    public class MockTestsController : Controller
    {
        private readonly IMockTestService _mockTestService;
        private readonly IMockTestResultService _resultService;
        private readonly IBatchService _batchService;
        private readonly ISubjectService _subjectService;
        private readonly IStudentService _studentService;

        public MockTestsController(
            IMockTestService mockTestService,
            IMockTestResultService resultService,
            IBatchService batchService,
            ISubjectService subjectService,
            IStudentService studentService)
        {
            _mockTestService = mockTestService;
            _resultService = resultService;
            _batchService = batchService;
            _subjectService = subjectService;
            _studentService = studentService;
        }

        public async Task<IActionResult> Index()
        {
            var tests = await _mockTestService.GetAllAsync();
            return View(tests);
        }

        public async Task<IActionResult> Create()
        {
            await LoadViewBagsAsync();
            return View(new CreateMockTestDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMockTestDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _mockTestService.AddAsync(model);
            TempData["Success"] = "Mock test created successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var test = await _mockTestService.GetByIdAsync(id);
            if (test == null) return NotFound();
            await LoadViewBagsAsync();
            return View(test);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(MockTestDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _mockTestService.UpdateAsync(model);
            TempData["Success"] = "Mock test updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mockTestService.DeleteAsync(id);
            TempData["Success"] = "Mock test deleted";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Results(Guid id)
        {
            var test = await _mockTestService.GetByIdAsync(id);
            if (test == null) return NotFound();

            var results = await _resultService.GetByMockTestAsync(id);
            ViewBag.MockTest = test;
            ViewBag.Results = results;
            ViewBag.Students = (await _studentService.GetAllAsync())
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.FullName });
            return View(new CreateMockTestResultDto { MockTestId = id });
        }

        [HttpPost]
        public async Task<IActionResult> Results(CreateMockTestResultDto model)
        {
            await _resultService.AddAsync(model);
            TempData["Success"] = "Marks recorded successfully";
            return RedirectToAction(nameof(Results), new { id = model.MockTestId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteResult(Guid id)
        {
            await _resultService.DeleteAsync(id);
            TempData["Success"] = "Result deleted";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Performance(Guid id)
        {
            var batch = await _batchService.GetByIdAsync(id);
            if (batch == null) return NotFound();

            var performance = await _resultService.GetBatchPerformanceAsync(id);
            ViewBag.BatchName = batch.Name;
            return View(performance);
        }

        private async Task LoadViewBagsAsync()
        {
            ViewBag.Batches = (await _batchService.GetAllAsync())
                .Select(b => new SelectListItem { Value = b.Id.ToString(), Text = b.Name });
            ViewBag.Subjects = (await _subjectService.GetAllAsync())
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });
        }
    }
}
