

using gym.Models.config;
using gym.Models.Entities;
using gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace gym.Repositories.Classes
{
    public class MemberRepository : ImemberRepository
    {
        private readonly GymdbContext gymdbContext;

        public MemberRepository(GymdbContext gymdbContext)
        {
            this.gymdbContext = gymdbContext;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await gymdbContext.members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            return await gymdbContext.members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, ct);
            
        }
    }
}
