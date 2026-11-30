using gym.Models.Entities;
using System.Linq.Expressions;

namespace gym.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberPlan, bool>> expression, CancellationToken ct = default);
    }
}
