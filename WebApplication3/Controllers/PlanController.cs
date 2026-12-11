using Microsoft.AspNetCore.Mvc;
using WebApplication3.Contexts;
using WebApplication3.ViewModel;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Repository.Interfaces;

namespace WebApplication3.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        public PlanController(IPlanRepository planRepository, IMemberShipRepository memberShipRepositor)
        {
            _planRepository = planRepository;
            this._memberShipRepository = memberShipRepositor;
        }
        
        public async Task<IActionResult> Index()
        {
                        var plans = await _planRepository.GetAllAsync();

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
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan cannot be edited.";
                return RedirectToAction(nameof(Index));
            }
            var updatePlanViewModel = new UpdateViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(updatePlanViewModel);
        }
        #endregion
        #region post
            [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateViewModel updateplan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updateplan);
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = " This plan cannot be edited.";
                return RedirectToAction(nameof(Index));
            }
            var HasCurrentMembershipsAsync = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasCurrentMembershipsAsync)
            {
                TempData["ErrorMessage"] = "This plan cannot be edited";
                return RedirectToAction(nameof(Index));
            }
            //modification
            plan.Description = updateplan.Description;
            plan.DurationDays = updateplan.DurationDays;
            plan.Price = updateplan.Price;
            plan.UpdatedAt = DateTime.Now;
            var result = await _planRepository.UpdateAsync(ct) > 0;
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "plan failed to update");
                return View(updateplan);
            }

            
        }
        #endregion
        #endregion
        
            
        
    }
}
