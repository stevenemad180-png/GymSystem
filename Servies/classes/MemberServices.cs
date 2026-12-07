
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
        private readonly IMemberShipRepository _memberShipRepository;

        public MemberServices(ImemberRepository memberRepository, IMapper mapper,IMemberShipRepository memberShipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _memberShipRepository = memberShipRepository;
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

        public async Task<bool> DeleteMemberAsync(
     int id,
     CancellationToken ct = default)
        {
            var memberToDelete =
                await _memberRepository.GetFirttOrDefault(
                    m => m.Id == id, ct);

            if (memberToDelete == null)
                return false;

            var memberShip =
                await _memberShipRepository.AnyAsync(
                    m => m.MemberId == id, ct);

            if (memberShip)
                return false;

            return await _memberRepository.DeleteAsync(
                memberToDelete, ct);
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

        public async Task<bool> UpdateMemberAsync(
            int id,
            MemberToUpdateViewModel upmember,
            CancellationToken ct = default)
        {
            // Check if member exists
            var existingMember =
                await _memberRepository.GetFirttOrDefault(
                    m => m.Id == id, ct);

            if (existingMember == null)
                return false;

            // Check duplicate email
            if (await _memberRepository.checkphoneoremil(
                m => m.Email == upmember.Email && m.Id != id, ct))
                return false;

            // Check duplicate phone
            if (await _memberRepository.checkphoneoremil(
                m => m.Phone == upmember.Phone && m.Id != id, ct))
                return false;

            // Map ViewModel into existing Entity
            _mapper.Map(upmember, existingMember);

            // Save changes once
            return await _memberRepository.updateAsync(ct);
        }
    }
}
