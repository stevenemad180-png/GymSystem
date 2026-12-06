
using gym.Repositories.Interfaces;
using gym.Servies.interfaces;
using gym.ViewModels.Member;

namespace gym.Servies.classes
{
    public class MemberServices : IMemberServiecs
    {
        private readonly ImemberRepository _memberRepository;

        public MemberServices(ImemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);

            return members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()

            });
        }

        public async Task<MemberDetailsView> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberByIdAsync(id, ct);
            if (member == null) return null;

            return new MemberDetailsView
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,

                Gender = member.Gender.ToString(),

                DateOfBirth = member.DateOfBirth.ToString(),

                Address = member.Address is null
           ? string.Empty
           : $"{member.Address.BuildingNumber}-{member.Address.Street}-{member.Address.City}"
            };

        }
    }
}
