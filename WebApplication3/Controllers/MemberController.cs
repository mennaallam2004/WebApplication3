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
    }
}
