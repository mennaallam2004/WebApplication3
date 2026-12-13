using Microsoft.AspNetCore.Mvc;
using WebApplication3.Contexts;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Repository.Interfaces;
using WebApplication3.Services.Interfaces;
using WebApplication3.ViewModel.Plan;
namespace WebApplication3.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;
       
        public PlanController(IPlanService planService)
        {
           
            _planService = planService;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planService.GetAllPlanAsync();
            return View(plans);

            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return View(planViewModels);
        }
        #region Edit
        #region Get
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id, ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "This plan cannot be edited.";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);

        }
        #endregion
        #region post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateViewModel updateplan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updateplan);
            var result = await _planService.UpdatePlanAsync(id, updateplan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = " Plan Updated Successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan failed to update.");
                return View(updateplan);
            }

        }
        #endregion
        #endregion
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
            }
            else
            {
                TempData["ErrorMessage"] = " Failed to change plan status.";
            }
            return RedirectToAction(nameof(Index));


        }
    }
}