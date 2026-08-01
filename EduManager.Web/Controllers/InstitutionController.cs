using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Enums;
using EduManager.Infrastructure.Auth;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "SystemAdmin")]
    public class InstitutionController : Controller
    {
        private readonly IInstitutionService _institutionService;
        private readonly IAcademicYearService _academicYearService;
        private readonly SessionManager _sessionManager;

        public InstitutionController(IInstitutionService institutionService, IAcademicYearService academicYearService, SessionManager sessionManager)
        {
            _institutionService = institutionService;
            _academicYearService = academicYearService;
            _sessionManager = sessionManager;
        }

        public async Task<IActionResult> Index()
        {
            var session = _sessionManager.GetUserSession();
            var institutionId = session?.InstitutionId;
            var institution = institutionId.HasValue
                ? await _institutionService.GetByIdAsync(institutionId.Value)
                : await _institutionService.GetAsync();

            institution ??= new InstitutionDto { Name = "My Institution", Type = InstitutionType.School };

            ViewBag.AcademicYears = (await _academicYearService.GetAllAsync())
                .Select(y => new SelectListItem { Value = y.Id.ToString(), Text = y.Name });
            return View(institution);
        }

        [HttpPost]
        public async Task<IActionResult> Index(InstitutionDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var session = _sessionManager.GetUserSession();
            if (session?.InstitutionId.HasValue == true)
            {
                model.Id = session.InstitutionId.Value;
                await _institutionService.UpdateAsync(model);
            }
            else
            {
                await _institutionService.SaveAsync(model);
            }

            TempData["Success"] = "Institution settings saved successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
