using GymManagmentSystem.Contexts;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    public class PlanController: Controller
    {
        private GymDbContext context = new GymDbContext();
        public async Task < IActionResult >Index()
        {
            var plans=await context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
