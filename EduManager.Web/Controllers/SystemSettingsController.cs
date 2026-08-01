using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin")]
    public class SystemSettingsController : Controller
    {
        private readonly ISystemSettingService _settingService;

        public SystemSettingsController(ISystemSettingService settingService)
        {
            _settingService = settingService;
        }

        public async Task<IActionResult> Index()
        {
            var settings = await _settingService.GetAllAsync();
            return View(settings);
        }

        public IActionResult Create()
        {
            return View(new SaveSystemSettingDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(SaveSystemSettingDto model)
        {
            if (!ModelState.IsValid) return View(model);
            await _settingService.SaveAsync(model);
            TempData["Success"] = "Setting saved successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var all = await _settingService.GetAllAsync();
            var setting = all.FirstOrDefault(s => s.Id == id);
            if (setting == null) return NotFound();
            return View(new SaveSystemSettingDto
            {
                Key = setting.Key,
                Value = setting.Value,
                Description = setting.Description,
                Category = setting.Category
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(SaveSystemSettingDto model)
        {
            if (!ModelState.IsValid) return View(model);
            await _settingService.SaveAsync(model);
            TempData["Success"] = "Setting updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _settingService.DeleteAsync(id);
            TempData["Success"] = "Setting deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}
