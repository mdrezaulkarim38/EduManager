using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant", "Teacher")]
    public class NotificationsController : Controller
    {
        private readonly INotificationService _notificationService;
        private readonly IStudentService _studentService;
        private readonly IGuardianService _guardianService;

        public NotificationsController(
            INotificationService notificationService,
            IStudentService studentService,
            IGuardianService guardianService)
        {
            _notificationService = notificationService;
            _studentService = studentService;
            _guardianService = guardianService;
        }

        public async Task<IActionResult> Index()
        {
            var notifications = await _notificationService.GetAllAsync();
            return View(notifications);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Students = (await _studentService.GetAllAsync())
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.FullName });
            ViewBag.Guardians = (await _guardianService.GetAllAsync())
                .Select(g => new SelectListItem { Value = g.Id.ToString(), Text = $"{g.Name} ({g.Relation})" });
            return View(new CreateNotificationDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateNotificationDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Students = (await _studentService.GetAllAsync())
                    .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.FullName });
                ViewBag.Guardians = (await _guardianService.GetAllAsync())
                    .Select(g => new SelectListItem { Value = g.Id.ToString(), Text = $"{g.Name} ({g.Relation})" });
                return View(model);
            }
            await _notificationService.SendAsync(model);
            TempData["Success"] = "Notification sent successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _notificationService.DeleteAsync(id);
            TempData["Success"] = "Notification deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}
