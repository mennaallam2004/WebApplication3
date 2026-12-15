using WebApplication3.ViewModel.Members;
using Microsoft.AspNetCore.Mvc;
using WebApplication3.Services.Interfaces;

namespace WebApplication3.Controllers
{
    public class MemberController : Controller
    {
       private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }
        public async Task<IActionResult>Details(int id,CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member  not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Create(CreateMemberViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.CreateMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "A Member With this Email or Phone Exists or Is not Enough");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member Created Successfuly";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult>Edit(int id,CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
                
            }
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int Id, UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.UpdateMemberDetailsAsync(Id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "No Changes Were Saved");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Details), new { Id });
        }

        [HttpGet]
        public async Task<IActionResult>Delete(int id,CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult>DeleteConfirmed(int id,CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
                if (result)
            {
                TempData["SuccessMessage"] = "Member deleted successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Cannot Be Deleted";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
