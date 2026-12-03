using GymManagement.Entities;
using GymManagement.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class PlansController : Controller
    {
        private static readonly List<Plan> _plans = new()
        {
            new Plan
            {
                Id = 1,
                Name = "Monthly Plan",
                Description = "Full access to gym equipment for 30 days.",
                DurationDays = 30,
                Price = 600m,
                IsActive = true
            },
            new Plan
            {
                Id = 2,
                Name = "Quarterly Plan",
                Description = "90-day membership with basic fitness assessment.",
                DurationDays = 90,
                Price = 1500m,
                IsActive = true
            }
        };

        public IActionResult Index()
        {
            var planViewModels = _plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            }).ToList();

            return View(planViewModels);
        }
    }
}
[HttpGet]
public IActionResult Edit(int id)
{
    var plan = _plans.FirstOrDefault(p => p.Id == id);
    if (plan == null)
    {
        return NotFound();
    }

    ViewBag.PlanId = plan.Id;

    var viewModel = new UpdatePlanViewModel
    {
        PlanName = plan.Name,
        Description = plan.Description,
        DurationDays = plan.DurationDays,
        Price = plan.Price
    };

    return View(viewModel);
}

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Edit(int id, UpdatePlanViewModel model)
{
    var plan = _plans.FirstOrDefault(p => p.Id == id);
    if (plan == null)
    {
        return NotFound();
    }

    if (!ModelState.IsValid)
    {
        ViewBag.PlanId = id;
        return View(model);
    }

    if (!string.IsNullOrWhiteSpace(model.PlanName))
    {
        plan.Name = model.PlanName;
    }

    plan.Description = model.Description;
    plan.DurationDays = model.DurationDays;
    plan.Price = model.Price;

    return RedirectToAction(nameof(Index));
}