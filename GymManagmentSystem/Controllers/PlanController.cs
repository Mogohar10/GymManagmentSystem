using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
namespace GymManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanController(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }



        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            var PlanViewModel = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Description = p.Description,
                PlanName = p.Name,
                DurationDay = p.DurationDay,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return View(PlanViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                //ToDO Error Message
                return RedirectToAction(nameof(Index));
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                //ToDO Error Message
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(plan);
            var PlanFromDb = await _planRepository.GetByIdAsync(id, ct);
            if (PlanFromDb is null || !PlanFromDb.IsActive)
            {
                //ToDO Error Message
                return RedirectToAction(nameof(Index));
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                //ToDO Error Message
                return RedirectToAction(nameof(Index));
            }

            PlanFromDb.Price = plan.Price;
            PlanFromDb.Description = plan.Description;
            PlanFromDb.DurationDay = plan.DurationDay;
            PlanFromDb.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct);
            if (result > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Failed To Edit Plan");

            var PlanViewModel = new EditPlanViewModel()
            {
                PlanName = plan.PlanName,
                Description = plan.Description,
                DurationDay = plan.DurationDay,
                Price = plan.Price
            };
            return View(PlanViewModel);
        }
    }
}