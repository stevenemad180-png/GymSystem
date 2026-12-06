using gym.ViewModels.Member;

namespace gym.Servies.interfaces
{
   public interface IMemberServiecs
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        public Task<MemberDetailsView> GetMemberByIdAsync(int id, CancellationToken ct = default);

    }
}
