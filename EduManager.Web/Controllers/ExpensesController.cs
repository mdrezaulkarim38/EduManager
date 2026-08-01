using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Infrastructure.Auth;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "Accountant")]
    public class ExpensesController : Controller
    {
        private readonly IExpenseService _expenseService;
        private readonly SessionManager _sessionManager;

        public ExpensesController(IExpenseService expenseService, SessionManager sessionManager)
        {
            _expenseService = expenseService;
            _sessionManager = sessionManager;
        }

        public async Task<IActionResult> Index()
        {
            var expenses = await _expenseService.GetAllAsync();
            ViewBag.Total = await _expenseService.GetTotalAsync();
            return View(expenses);
        }

        public IActionResult Create()
        {
            return View(new CreateExpenseDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateExpenseDto model)
        {
            var user = _sessionManager.GetUserSession();
            if (user == null) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid) return View(model);
            await _expenseService.AddAsync(model, user.UserId);
            TempData["Success"] = "Expense recorded successfully";
            return RedirectToAction(nameof(Index));
        }

        [EduAuthorize("Admin")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var expense = await _expenseService.GetByIdAsync(id);
            if (expense == null) return NotFound();
            return View(expense);
        }

        [HttpPost]
        [EduAuthorize("Admin")]
        public async Task<IActionResult> Edit(ExpenseDto model)
        {
            if (!ModelState.IsValid) return View(model);
            await _expenseService.UpdateAsync(model);
            TempData["Success"] = "Expense updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _expenseService.DeleteAsync(id);
            TempData["Success"] = "Expense deleted";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [EduAuthorize("Admin")]
        public async Task<IActionResult> Approve(Guid id)
        {
            await _expenseService.ApproveAsync(id);
            TempData["Success"] = "Expense approved";
            return RedirectToAction(nameof(Index));
        }
    }
}
