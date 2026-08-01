using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Infrastructure.Auth;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize]
    public class NoticesController : Controller
    {
        private readonly INoticeService _noticeService;
        private readonly SessionManager _sessionManager;

        public NoticesController(INoticeService noticeService, SessionManager sessionManager)
        {
            _noticeService = noticeService;
            _sessionManager = sessionManager;
        }

        public async Task<IActionResult> Index()
        {
            var notices = await _noticeService.GetAllAsync();
            return View(notices);
        }

        [EduAuthorize("Admin", "OfficeAssistant")]
        public IActionResult Create()
        {
            return View(new CreateNoticeDto());
        }

        [HttpPost]
        [EduAuthorize("Admin", "OfficeAssistant")]
        public async Task<IActionResult> Create(CreateNoticeDto model)
        {
            var user = _sessionManager.GetUserSession();
            if (user == null) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid) return View(model);
            await _noticeService.AddAsync(model, user.UserId);
            TempData["Success"] = "Notice published successfully";
            return RedirectToAction(nameof(Index));
        }

        [EduAuthorize("Admin", "OfficeAssistant")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var all = await _noticeService.GetAllAsync();
            var notice = all.FirstOrDefault(n => n.Id == id);
            if (notice == null) return NotFound();
            return View(notice);
        }

        [HttpPost]
        [EduAuthorize("Admin", "OfficeAssistant")]
        public async Task<IActionResult> Edit(NoticeDto model)
        {
            if (!ModelState.IsValid) return View(model);
            await _noticeService.UpdateAsync(model);
            TempData["Success"] = "Notice updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [EduAuthorize("Admin", "OfficeAssistant")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _noticeService.DeleteAsync(id);
            TempData["Success"] = "Notice deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}
