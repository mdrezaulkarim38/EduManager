using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "OfficeAssistant")]
    public class BatchFeePlansController : Controller
    {
        private readonly IBatchFeePlanService _feePlanService;
        private readonly IBatchService _batchService;

        public BatchFeePlansController(IBatchFeePlanService feePlanService, IBatchService batchService)
        {
            _feePlanService = feePlanService;
            _batchService = batchService;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _feePlanService.GetAllAsync();
            return View(plans);
        }

        public async Task<IActionResult> Create()
        {
            await LoadViewBagsAsync();
            return View(new CreateBatchFeePlanDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBatchFeePlanDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _feePlanService.AddAsync(model);
            TempData["Success"] = "Fee plan created successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var all = await _feePlanService.GetAllAsync();
            var plan = all.FirstOrDefault(p => p.Id == id);
            if (plan == null) return NotFound();
            await LoadViewBagsAsync();
            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BatchFeePlanDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBagsAsync();
                return View(model);
            }
            await _feePlanService.UpdateAsync(model);
            TempData["Success"] = "Fee plan updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _feePlanService.DeleteAsync(id);
            TempData["Success"] = "Fee plan deleted";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadViewBagsAsync()
        {
            ViewBag.Batches = (await _batchService.GetAllAsync())
                .Select(b => new SelectListItem { Value = b.Id.ToString(), Text = b.Name });
        }
    }
}
