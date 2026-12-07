using gym.Models.Entities;
using System.Linq.Expressions;

namespace gym.Repositories.Interfaces
{
    public interface ImemberRepository
    {
        public Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        public Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct = default);

        public Task<bool> AddMemberAsync(Member member, CancellationToken ct = default);
        public Task<bool> updateAsync(CancellationToken ct = default);
       public Task<bool> checkphoneoremil(Expression<Func<Member, bool>> exp,CancellationToken ct = default);

        Task<Member?> GetFirttOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
        Task<bool> DeleteAsync(Member member, CancellationToken ct = default);

    }
}
