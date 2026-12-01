using GymManagmentSystem.Contexts;
using GymManagmentSystem.Repositories;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
    public class PlanController: Controller 
        private readonly IPlanRepository planRepo= new PlanRebository();
    {
        public PlanController (IPlanRepository planRepo)
        {
            this.planRepo = planRepo;
        }
        public async Task <IActionResult>Index()
        {
            var plans = await planRepo.GetAllAsync();
            return View(plans);
        }
    public async Task<IActionResult>Edit(int id,CancellationToken ct=default)

    {
        var plan= await planRebo.GetByIdAsync(id, ct);
        if(plan is null|| !plan.IsActive)
        {
            return NotFound();
        }

    }
    }
}
