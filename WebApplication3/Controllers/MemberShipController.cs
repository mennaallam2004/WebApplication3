using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata;
using WebApplication3.Services.Interfaces;
using WebApplication3.ViewModel.MemberShip;

namespace WebApplication3.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;
        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }
        #region index
        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _memberShipService.GetAllMemberShipAsync(ct));
        #endregion
        #region create
        [HttpGet]
        public async Task<IActionResult>Create(int? memberId, CancellationToken ct)
        {
            await PopulateDropdownAsync(ct);
            return View(new CreateMemberShipViewModel { MemberId = memberId??0,StartDate=DateTime.Today });

        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct)
        {

            if (ModelState.IsValid)
            {
                var result = await _memberShipService.CreateMembershipAsync(model, ct);
                if (result)
                {

                    TempData["SuccessMessage"] = "Membership Created Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Can Not Create This Membership");
            }
            await PopulateDropdownAsync(ct);
            return View(model);
        }
        #endregion
        #region cancel
        [HttpPost]
        public async Task<IActionResult>Cancel(int membershipId,CancellationToken ct)
        {
            var result = await _memberShipService.CancelMemberShipAsync(membershipId, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "membership cancelled";
            }
            else
            {
                TempData["Errormessage"] = "can not cancel this membership";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
        private async Task PopulateDropdownAsync(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _memberShipService.GetPLansForDropDownAsync(ct), "Id", "Name");
        }
    }
}
