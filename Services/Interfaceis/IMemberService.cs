using GymManagmentMVC02.ViewModels;

namespace GymManagmentMVC02.Services.Interfaceis
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default);
    }
}
