using AutoMapper;
using WebApplication2.entites;
using WebApplication2.Repositories;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.MemberViewModels;

namespace WebApplication2.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMembershipRepository membershipRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var IsOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!IsOld) return false;

            var emailExists = await _memberRepository.AnyAsync(m => m.email == model.Email, ct);
            var phoneExists = await _memberRepository.AnyAsync(m => m.phone == model.Phone, ct);
            if (emailExists || phoneExists) return false;

            var member = _mapper.Map<CreateMemberViewModel, member>(model);
            return await _memberRepository.AddAsync(member, ct) > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);

            var membersViewModel = _mapper.Map<IEnumerable<member>, IEnumerable<MemberViewModel>>(members);
            return membersViewModel;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(memberId, ct);
            if (member is null) return null;
            var memberViewModel = _mapper.Map<MemberDetailsViewModel>(member);
            return memberViewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.id == id, ct: ct);

            if (member is not null)
            {
                return _mapper.Map<member, UpdateMemberViewModel>(member);
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var hasActiveMembership = await _membershipRepository.AnyAsync(m => m.memberid == id, ct);
            if (hasActiveMembership)
                return false;

            var member = await _memberRepository.FirstOrDefaultAsync(x => x.id == id, true, ct);
            if (member is null) return false;

            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var EmailExists = await _memberRepository.AnyAsync(m => m.email == model.Email && m.id != id, ct);
            if (EmailExists) return false;

            var phoneExists = await _memberRepository.AnyAsync(m => m.phone == model.Phone && m.id != id, ct);
            if (phoneExists) return false;

            var member = await _memberRepository.FirstOrDefaultAsync(x => x.id == id, true, ct);
            if (member is null) return false;

            _mapper.Map(model, member);
            member.updatedate = DateTime.UtcNow;

            return await _memberRepository.UpdateAsync(ct) > 0;
        }
    }
}
