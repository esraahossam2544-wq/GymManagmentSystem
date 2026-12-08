using GymManagmentSystem.Models.Entities;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IPlanSevice
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct=default);


    }
}
