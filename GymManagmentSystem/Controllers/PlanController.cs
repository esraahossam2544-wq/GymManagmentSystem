using GymManagmentSystem.Contexts;
using GymManagmentSystem.Repositories;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagmentSystem.ViewModels;

namespace GymManagmentSystem.Controllers
{
    public class PlanController: Controller
    {
        private readonly IPlanRepository planRepo = new PlanRepository();

        public object planRebo { get; private set; }

        public PlanController (IPlanRepository planRepo)
        {
            this.planRepo = planRepo;
        }
        public async Task <IActionResult>Index()
        {
            var plans = await planRepo.GetAllPlansAsync();
            return View(plans);
        }
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)

    {
            var plan = await planRebo.(id, ct);
        if(plan is null|| !plan.IsActive)
        {
            return NotFound();
        }

    }
    }
}
