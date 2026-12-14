using AutoMapper;
using GymManagmentMVC02.Models;
using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Interfaceis;
using GymManagmentMVC02.ViewModels;
using GymManagmentMVC02.ViewModels.Trainer;

namespace GymManagmentMVC02.Services.Implementation
{
    public class MemberService : IMemberService
    {
        public readonly IMemberRepo _memberRepo;
        public readonly IMapper _mapper;
        public readonly IMemberShipRepo _MemberShipRepo;
        private readonly IAttachmentService attachment;

        public MemberService(IMemberRepo MemRepo,
                                IMapper mapper, 
                                    IMemberShipRepo memberShipRepo,
                                        IAttachmentService attachment
                                                )
        {
            _memberRepo = MemRepo;
            this._mapper = mapper;
            this._MemberShipRepo = memberShipRepo;
            this.attachment = attachment;
        }


        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member =await _memberRepo.GetByIdAsync(id, ct);
           
            var memberVM = _mapper.Map<MemberDetailsViewModel>(member);

            return memberVM;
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

        public async Task<bool> AddAsync(CreateMemberViewModel CreateMemberVM, CancellationToken ct = default)
        {
            if (await _memberRepo.AnyAsync(m => m.Email == CreateMemberVM.Email || m.Phone == CreateMemberVM.Phone, ct))
            return false;

           using var stream = CreateMemberVM.PhotoFile.OpenReadStream();
            var Photo = await attachment.UploadAsync(stream,CreateMemberVM.PhotoFile.FileName,"MembersPhoto",ct);
            
            var member = _mapper.Map<Member>(CreateMemberVM);
            member.Photo = Photo;

            var Result = await _memberRepo.AddAsync(member, ct) > 0;
            if(Result == false)
            {
                attachment.Delete(member.Photo,"MembersPhoto");
            }
            return Result;
        }

        public async Task<UpdateMemberViewModel> GetMemberForUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetByIdAsync(id, ct);
            if(member == null) return null; 
            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMemberVM, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetByIdAsync(id, ct);
            if (member is null) return false;
            
                var emailPhoneExists = await _memberRepo.AnyAsync(m=>m.Id != id && (m.Email == updateMemberVM.Email || m.Phone == updateMemberVM.Phone), ct);
                if (emailPhoneExists)
                {
                    return false;
                }
               
                _mapper.Map(updateMemberVM, member);

               
            return  await _memberRepo.UpdateAsync( ct) > 0;

        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetByIdAsync(id, ct);
            if (member is null) return false;

            var flag = await _MemberShipRepo.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, ct);
            if (flag) return false;

            var result = await _memberRepo.DeleteAsync(member, ct)>0;
            if(result && member.Photo is not null)
            {
                attachment.Delete(member.Photo, "MembersPhoto");
            }
            return result;
        }

        public Task<string?> GetmemberPhotoAsync(int id, CancellationToken ct = default)
        {
           return _memberRepo.GetPhotoAsync(id, ct);

        }
    }
}