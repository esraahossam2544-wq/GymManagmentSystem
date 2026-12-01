using GymManagmentSystem.Contexts;
using GymManagmentSystem.Models.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories
{
    public class PlanRebository : IPlanRepository
    {
        public PlanRebository(GymDbContext dbContext)
        {
           this.dbContext = dbContext;
        }


        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
           return await dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Plans.AsNoTracking().FirstAsync([id], cancellationToken:ct);
        }
    }
}
