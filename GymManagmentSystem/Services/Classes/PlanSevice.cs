using GymManagmentSystem.Services.Interfaces;

namespace GymManagmentSystem.Services.Classes
{
    public class PlanSevice : IPlanSevice
    {
        public PlanSevice()
        {
            
        }
        public Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
