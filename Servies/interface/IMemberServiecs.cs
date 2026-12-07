using gym.ViewModels.Member;

namespace gym.Servies.interfaces
{
   public interface IMemberServiecs
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        public Task<MemberDetailsView> GetMemberByIdAsync(int id, CancellationToken ct = default);
        public Task<bool> AddMemberAsync(CreateMemberViewModel member, CancellationToken ct = default);
        Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, MemberToUpdateViewModel member, CancellationToken ct = default);
        Task <bool> DeleteMemberAsync(int id, CancellationToken ct = default);
    }
}
