using GymManagmentSystem.Models.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool>AnyAsync(Expression<Func<Membership,bool>>expression, CancellationToken ct=default);
    }
}
