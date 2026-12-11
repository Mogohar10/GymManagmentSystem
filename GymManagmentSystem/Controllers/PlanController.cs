using GymManagmentSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GymManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        public async Task<IActionResult> Index()
        {
            using GymDbContext context = new GymDbContext();
            var plans = await context.Plan.ToListAsync();
            return View(plans);
        }
    }
}