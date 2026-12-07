using AutoMapper;
using WebApplication2.Repositories;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.PlanViewModels;

namespace WebApplication2.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository, IMapper mapper)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllPlansAsync(ct);
            var plansViewModel = _mapper.Map<IEnumerable<PlanViewModel>>(plans);
            return plansViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan == null)
            {
                return null;
            }
            if (!plan.isactive)
            {
                return null;
            }
            var hasActiveMembership = await HasActiveMemberShipAsync(planId, ct);
            if (hasActiveMembership)
            {
                return null;
            }
            var planViewModel = _mapper.Map<UpdatePlanViewModel>(plan);
            return planViewModel;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan == null || !plan.isactive)
            {
                return false;
            }

            var hasActiveMembership = await HasActiveMemberShipAsync(id, ct);
            if (hasActiveMembership)
            {
                return false;
            }

            _mapper.Map(updatedPlan, plan);

            plan.updatedate = DateTime.UtcNow;
            return await _planRepository.UpdateAsync(ct) > 0;
        }

        private async Task<bool> HasActiveMemberShipAsync(int planId, CancellationToken ct)
        {
            return await _membershipRepository.AnyAsync(m => m.planid == planId, ct);
        }
    }
}
