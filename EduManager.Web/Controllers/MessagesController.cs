using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using EduManager.Infrastructure.Auth;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize]
    public class MessagesController : Controller
    {
        private readonly IMessageService _messageService;
        private readonly IGenericRepository<User> _userRepository;
        private readonly SessionManager _sessionManager;

        public MessagesController(IMessageService messageService, IGenericRepository<User> userRepository, SessionManager sessionManager)
        {
            _messageService = messageService;
            _userRepository = userRepository;
            _sessionManager = sessionManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = _sessionManager.GetUserSession();
            if (user == null) return RedirectToAction("Login", "Auth");

            var inbox = await _messageService.GetInboxAsync(user.UserId);
            return View(inbox);
        }

        public async Task<IActionResult> Sent()
        {
            var user = _sessionManager.GetUserSession();
            if (user == null) return RedirectToAction("Login", "Auth");

            var sent = await _messageService.GetSentAsync(user.UserId);
            return View(sent);
        }

        public async Task<IActionResult> Compose()
        {
            ViewBag.Users = await GetUserSelectListAsync();
            return View(new SendMessageDto());
        }

        [HttpPost]
        public async Task<IActionResult> Compose(SendMessageDto model)
        {
            var user = _sessionManager.GetUserSession();
            if (user == null) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                ViewBag.Users = await GetUserSelectListAsync();
                return View(model);
            }

            await _messageService.SendAsync(model, user.UserId);
            TempData["Success"] = "Message sent successfully";
            return RedirectToAction(nameof(Sent));
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var user = _sessionManager.GetUserSession();
            if (user == null) return RedirectToAction("Login", "Auth");

            await _messageService.MarkAsReadAsync(id);
            var all = await _messageService.GetInboxAsync(user.UserId);
            var message = all.FirstOrDefault(m => m.Id == id);
            if (message == null)
            {
                var sent = await _messageService.GetSentAsync(user.UserId);
                message = sent.FirstOrDefault(m => m.Id == id);
            }
            if (message == null) return NotFound();
            return View(message);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _messageService.DeleteAsync(id);
            TempData["Success"] = "Message deleted";
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetUserSelectListAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(u => new SelectListItem
            {
                Value = u.Id.ToString(),
                Text = $"{u.FullName} ({u.Role})"
            }).ToList();
        }
    }
}
