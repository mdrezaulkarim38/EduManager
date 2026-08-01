using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Infrastructure.Auth;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "Accountant")]
    public class TuitionController : Controller
    {
        private readonly ITuitionFeeService _feeService;
        private readonly IPaymentService _paymentService;
        private readonly SessionManager _sessionManager;

        public TuitionController(
            ITuitionFeeService feeService,
            IPaymentService paymentService,
            SessionManager sessionManager)
        {
            _feeService = feeService;
            _paymentService = paymentService;
            _sessionManager = sessionManager;
        }

        public async Task<IActionResult> Index()
        {
            var fees = await _feeService.GetAllAsync();
            return View(fees);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTuitionFeeDto model)
        {
            if (!ModelState.IsValid) return View(model);
            await _feeService.CreateAsync(model);
            TempData["Success"] = "Tuition fee created successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Payments()
        {
            var payments = await _paymentService.GetAllAsync();
            return View(payments);
        }

        public async Task<IActionResult> Receipt(Guid id)
        {
            var payment = await _paymentService.GetByIdAsync(id);
            if (payment == null) return NotFound();
            return View(payment);
        }

        public IActionResult RecordPayment()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RecordPayment(CreatePaymentDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _sessionManager.GetUserSession();
            await _paymentService.CreateAsync(model, user!.UserId);

            TempData["Success"] = "Payment recorded successfully";
            return RedirectToAction(nameof(Payments));
        }
    }
}
