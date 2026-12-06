
using AutoMapper;
using gym.Models.Entities;
using gym.Repositories.Interfaces;
using gym.Servies.interfaces;
using gym.ViewModels.Member;

namespace gym.Servies.classes
{
    public class MemberServices : IMemberServiecs
    {
        private readonly ImemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberServices(ImemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<bool> AddMemberAsync(CreateMemberViewModel newmember, CancellationToken ct = default)
        {
            var isDuplicate = await _memberRepository.checkphoneoremil(m => m.Phone == newmember.Phone || m.Email == newmember.Email, ct);
            if (isDuplicate)
            {
                return false;
            }

            var newMember = _mapper.Map<Member>(newmember);
            return await _memberRepository.AddMemberAsync(newMember, ct);
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);

           var memberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return memberViewModels;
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

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var UpdatedMember = await _memberRepository.GetFirttOrDefault(m => m.Id == id, ct);
            if (UpdatedMember == null) return null;
            var memberToUpdate = _mapper.Map<MemberToUpdateViewModel>(UpdatedMember);
            return memberToUpdate;
        }
    }
}
