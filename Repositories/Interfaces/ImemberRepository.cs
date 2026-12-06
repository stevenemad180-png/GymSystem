using gym.Models.Entities;

namespace gym.Repositories.Interfaces
{
    public interface ImemberRepository
    {
        public Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        public Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct = default);
    }
}
