using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant")]
    public class ClassesController : Controller
    {
        private readonly IClassService _classService;

        public ClassesController(IClassService classService)
        {
            _classService = classService;
        }

        public async Task<IActionResult> Index()
        {
            var classes = await _classService.GetAllAsync();
            return View(classes);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ClassDto model)
        {
            if (!ModelState.IsValid) return View(model);
            await _classService.AddAsync(model);
            TempData["Success"] = "Class created successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
