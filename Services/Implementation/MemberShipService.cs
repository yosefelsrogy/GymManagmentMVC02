using AutoMapper;
using GymManagmentMVC02.Models;
using GymManagmentMVC02.Repositories.Implemintations;
using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Interfaceis;
using GymManagmentMVC02.ViewModels.MemberShip;
using Microsoft.Azure.Management.ResourceManager.Fluent.Models;
using System.Numerics;
using System.Reactive.Joins;

namespace GymManagmentMVC02.Services.Implementation
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepo memberShipRepo;
        private readonly IGenericRepo<Member> memberRepo;
        private readonly IplanRepo planRepo;
        private readonly IMapper mapper;

        public MemberShipService(IMemberShipRepo memberShipRepo
                                    ,IGenericRepo<Member> memberRepo
                                    , IGenericRepo<PlanMember> _memperShipRepo
                                    , IplanRepo planRepo
                                        , IMapper mapper)
        {
            this.memberShipRepo = memberShipRepo;
            this.memberRepo = memberRepo;
            this.planRepo = planRepo;
            this.mapper = mapper;
        }

        public async Task<bool> CanceleMemberShipAsync(int MemberShipId, CancellationToken ct)
        {
            var mem = await memberShipRepo.GetByIdAsync(MemberShipId, ct);
            if (mem is null || mem.EndDate <= DateTime.Now) return false;
             //UpComing
            if (mem.StartDate > DateTime.Now)
            {
                return await memberShipRepo.DeleteAsync(mem, ct) > 0;
            }
            else
            {
                //Update & KeepIT
                mem.EndDate = DateTime.Now;
                mem.UpdatedAt = DateTime.Now;
                return await memberRepo.UpdateAsync(ct)>0;
            }

        }

        public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel CreateMemberShip, CancellationToken ct = default)
        {
            if (!await memberRepo.AnyAsync(m => m.Id == CreateMemberShip.MemberId, ct)) return false;
           var plan = await planRepo.GetByIdAsync(CreateMemberShip.PlanId,ct);
            if (plan is null || !plan.IsActive) return false;
            var startdate = CreateMemberShip.StartDate ?? DateTime.Now;
            if (startdate.Date < DateTime.Now.Date)
                return false;
            var LatestDate = await memberShipRepo.GetLatesEndDate(CreateMemberShip.MemberId, DateTime.Now, ct);
            if (LatestDate.HasValue && startdate < LatestDate.Value)
                startdate = LatestDate.Value;
            /////////////////////////////
            var memberShip = new PlanMember()
            {
                MemberId = CreateMemberShip.MemberId,
                PlanId = CreateMemberShip.PlanId,
                StartDate = startdate,
                EndDate = startdate.AddDays(plan.DurationDays)
            };
            return await memberShipRepo.AddAsync(memberShip, ct) > 0;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await memberShipRepo.GetAllMembershipsAsync(ct: ct);
            var memberShipVm = mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
            return memberShipVm;
        }

        public async Task<IEnumerable<MemberDropdownViewModel>> GetMemberForDropDown(CancellationToken ct = default)
        {
           var memberVmv = await memberRepo.GetAllAsync(ct);
            var memberDropDownVm = mapper.Map<IEnumerable<MemberDropdownViewModel>>(memberVmv);
            return memberDropDownVm ?? Enumerable.Empty<MemberDropdownViewModel>();
        }

        public async Task<IEnumerable<PlanDropdownViewModel>> GetPlanForDropDown(CancellationToken ct = default)
        {
            var Plan = await planRepo.GetAllPlansAsync(p=>p.IsActive==true, ct: ct);
            var PlanVm = mapper.Map<IEnumerable<PlanDropdownViewModel>>(Plan);
            return PlanVm ?? Enumerable.Empty<PlanDropdownViewModel>();
        }
    }
}

