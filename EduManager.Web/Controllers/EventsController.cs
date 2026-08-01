using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Infrastructure.Auth;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize]
    public class EventsController : Controller
    {
        private readonly IEventService _eventService;
        private readonly SessionManager _sessionManager;

        public EventsController(IEventService eventService, SessionManager sessionManager)
        {
            _eventService = eventService;
            _sessionManager = sessionManager;
        }

        public async Task<IActionResult> Index()
        {
            var events = await _eventService.GetAllAsync();
            return View(events);
        }

        [EduAuthorize("Admin", "OfficeAssistant")]
        public IActionResult Create()
        {
            return View(new CreateEventDto());
        }

        [HttpPost]
        [EduAuthorize("Admin", "OfficeAssistant")]
        public async Task<IActionResult> Create(CreateEventDto model)
        {
            var user = _sessionManager.GetUserSession();
            if (user == null) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid) return View(model);
            await _eventService.AddAsync(model, user.UserId);
            TempData["Success"] = "Event created successfully";
            return RedirectToAction(nameof(Index));
        }

        [EduAuthorize("Admin", "OfficeAssistant")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var all = await _eventService.GetAllAsync();
            var evt = all.FirstOrDefault(e => e.Id == id);
            if (evt == null) return NotFound();
            return View(evt);
        }

        [HttpPost]
        [EduAuthorize("Admin", "OfficeAssistant")]
        public async Task<IActionResult> Edit(EventDto model)
        {
            if (!ModelState.IsValid) return View(model);
            await _eventService.UpdateAsync(model);
            TempData["Success"] = "Event updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [EduAuthorize("Admin", "OfficeAssistant")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _eventService.DeleteAsync(id);
            TempData["Success"] = "Event deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}
