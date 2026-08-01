using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant")]
    public class DocumentsController : Controller
    {
        private readonly IDocumentService _documentService;
        private readonly IStudentService _studentService;

        public DocumentsController(IDocumentService documentService, IStudentService studentService)
        {
            _documentService = documentService;
            _studentService = studentService;
        }

        public async Task<IActionResult> Index()
        {
            var documents = await _documentService.GetAllAsync();
            return View(documents);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Students = await GetStudentSelectListAsync();
            return View(new CreateDocumentDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDocumentDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Students = await GetStudentSelectListAsync();
                return View(model);
            }
            await _documentService.AddAsync(model);
            TempData["Success"] = "Document added successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var all = await _documentService.GetAllAsync();
            var document = all.FirstOrDefault(d => d.Id == id);
            if (document == null) return NotFound();
            ViewBag.Students = await GetStudentSelectListAsync();
            return View(document);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(DocumentDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Students = await GetStudentSelectListAsync();
                return View(model);
            }
            await _documentService.UpdateAsync(model);
            TempData["Success"] = "Document updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Verify(Guid id)
        {
            await _documentService.VerifyAsync(id);
            TempData["Success"] = "Document verified";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _documentService.DeleteAsync(id);
            TempData["Success"] = "Document deleted";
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
