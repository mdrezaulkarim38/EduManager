using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant")]
    public class CertificatesController : Controller
    {
        private readonly ICertificateService _certificateService;
        private readonly IStudentService _studentService;

        public CertificatesController(ICertificateService certificateService, IStudentService studentService)
        {
            _certificateService = certificateService;
            _studentService = studentService;
        }

        public async Task<IActionResult> Index()
        {
            var certificates = await _certificateService.GetAllAsync();
            return View(certificates);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Students = await GetStudentSelectListAsync();
            return View(new CreateCertificateDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCertificateDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Students = await GetStudentSelectListAsync();
                return View(model);
            }
            await _certificateService.AddAsync(model);
            TempData["Success"] = "Certificate issued successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _certificateService.DeleteAsync(id);
            TempData["Success"] = "Certificate deleted";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Print(Guid id)
        {
            var all = await _certificateService.GetAllAsync();
            var certificate = all.FirstOrDefault(c => c.Id == id);
            if (certificate == null) return NotFound();
            return View(certificate);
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
