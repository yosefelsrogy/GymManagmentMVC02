using GymManagement.ViewModels.Trainers;
using GymManagmentMVC02.ViewModels;
using GymManagmentMVC02.ViewModels.Trainer;

namespace GymManagmentMVC02.Services.Interfaceis
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> AddAsync(CreateMemberViewModel CreateMemberVM, CancellationToken ct = default);
        Task<UpdateMemberViewModel> GetMemberForUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMemberVM, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
        Task<string?> GetmemberPhotoAsync(int id, CancellationToken ct = default);
    }
}
