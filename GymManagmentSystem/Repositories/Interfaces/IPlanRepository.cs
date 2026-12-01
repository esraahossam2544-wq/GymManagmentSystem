

using GymManagmentSystem.Models.Entities;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct=default);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
    }
}
