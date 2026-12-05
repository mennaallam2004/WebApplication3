using Microsoft.AspNetCore.Mvc;
using WebApplication3.Contexts;
using Microsoft.EntityFrameworkCore;

namespace WebApplication3.Controllers
{
    public class PlanController1 : Controller
    {
        private readonly GymDbContext dbContext;
        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
