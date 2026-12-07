

using gym.Models.config;
using gym.Models.Entities;
using gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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

        public async Task<bool> AddMemberAsync(Member member, CancellationToken ct = default)
        {
            await gymdbContext.members.AddAsync(member, ct);
           return await updateAsync(ct);
           
        }

        public async Task<bool> updateAsync(CancellationToken ct = default)
        {
            try
            {
                return await gymdbContext.SaveChangesAsync(ct) > 0;
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public async Task<bool> checkphoneoremil(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await gymdbContext.members.AnyAsync(exp, ct);
        }

        public async Task<Member?> GetFirttOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await gymdbContext.members.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<bool> DeleteAsync(Member member, CancellationToken ct = default)
        {
        gymdbContext.Remove(member);
            return await updateAsync(ct);
        }
    }
}
