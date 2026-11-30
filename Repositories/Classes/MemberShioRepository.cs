using gym.Models.config;
using gym.Models.Entities;
using gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace gym.Repositories.Classes
{
    public class MemberShioRepository : IMemberShipRepository
    {
        private readonly GymdbContext gymdb;

        public MemberShioRepository(GymdbContext gymdb )
        {
            this.gymdb = gymdb;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberPlan, bool>> expression, CancellationToken ct = default)
        {
            return await gymdb.memberPlans.AnyAsync(expression, ct);
        }
    }
}
