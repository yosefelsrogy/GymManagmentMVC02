using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Interfaceis;
using GymManagmentMVC02.ViewModels;

namespace GymManagmentMVC02.Services.Implementation
{
    public class MemberService : IMemberService
    {
        public readonly IMemberRepo _memberRepo;
        public MemberService(IMemberRepo MemRepo)
        {
            _memberRepo = MemRepo;
        }


        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member =await _memberRepo.GetByIdAsync(id, ct);
           
            var memberViewModel = new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                Address= $"{member.Address.Street}, {member.Address.City}- {member.Address.Street}- {member.Address.BuildingNumber}"
            };

            return memberViewModel;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);
            
            return members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString(),
            });
        }
    }
}
