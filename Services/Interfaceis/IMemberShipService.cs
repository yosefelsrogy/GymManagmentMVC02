using GymManagmentMVC02.Models;
using GymManagmentMVC02.ViewModels.MemberShip;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Services.Interfaceis
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync( CancellationToken ct = default);
        Task<IEnumerable<PlanDropdownViewModel>> GetPlanForDropDown(CancellationToken ct = default);
        Task<IEnumerable<MemberDropdownViewModel>> GetMemberForDropDown(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMemberShipViewModel CreateMemberShip, CancellationToken ct = default);
        Task<bool> CanceleMemberShipAsync(int MemberShipId, CancellationToken ct);
    }
}
