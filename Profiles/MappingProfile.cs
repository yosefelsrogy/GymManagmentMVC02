using AutoMapper;
using GymManagement.ViewModels.SessionViewModels;
using GymManagement.ViewModels.Trainer;
using GymManagement.ViewModels.Trainers;
using GymManagmentMVC02.Models;
using GymManagmentMVC02.ViewModels;
using GymManagmentMVC02.ViewModels.MemberShip;
using GymManagmentMVC02.ViewModels.Trainer;

namespace GymManagmentMVC02.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
           MemberMapping();
            MemberShipMapping();
            SessionMapping();
        }
        public void MemberMapping()
        {
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d=>d.Address, opt => opt.MapFrom(s => new Address
                {
                    Street = s.Street,
                    City = s.City,
                    BuildingNumber = s.BuildingNumber,
                }));
            
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(d => d.Name, opt => opt.Ignore())
                .AfterMap((s, d) => 
                {

                    d.Address.BuildingNumber = s.BuildingNumber;
                    d.Address.Street = s.Street;
                        d.Address.City = s.City;
                    d.UpdatedAt = DateTime.Now;
                });

            // Trainer Mapping
            CreateMap<Trainer, TrainerDetailsViewModel>()
    .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(d => d.Address, opt => opt.MapFrom(s => new Address
                {
                    Street = s.Street,
                    City = s.City,
                    BuildingNumber = s.BuildingNumber,
                }));

            CreateMap<Trainer, TrainerUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));
            CreateMap<TrainerUpdateViewModel, Trainer>()
                .ForMember(d => d.Name, opt => opt.Ignore())
                .AfterMap((s, d) =>
                {

                    d.Address.BuildingNumber = s.BuildingNumber;
                    d.Address.Street = s.Street;
                    d.Address.City = s.City;
                    d.UpdatedAt = DateTime.Now;
                });

        }

        public void MemberShipMapping()
        {
            CreateMap<PlanMember, MemberShipViewModel>()
                .ForMember(m => m.PlanName, opt => opt.MapFrom(s => s.Plan.Name))
                .ForMember(m=>m.MemberName,o=>o.MapFrom(s=>s.Member.Name));
            CreateMap<Member, MemberDropdownViewModel>()
                .ForMember(d => d.MemberId, opt => opt.MapFrom(s => s.Id))
                .ForMember(d => d.MemberName, opt => opt.MapFrom(s => s.Name));
            CreateMap<Plans, PlanDropdownViewModel>()
                .ForMember(d => d.PlanId, opt => opt.MapFrom(s => s.Id))
                    .ForMember(d => d.PlanName, opt => opt.MapFrom(s => s.Name));

        }

        public void SessionMapping()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(m => m.TrainerName, opt => opt.MapFrom(s => s.Trainer.Name));
            CreateMap<Session,UpdateSessionViewModel>();


            CreateMap<UpdateSessionViewModel, Session>();
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<SessionViewModel,Session>();
            CreateMap<Trainer, TrainerSelectViewModel>();


            //CreateMap<Member, MemberDropdownViewModel>()
            //    .ForMember(d => d.MemberId, opt => opt.MapFrom(s => s.Id))
            //    .ForMember(d => d.MemberName, opt => opt.MapFrom(s => s.Name));
            //CreateMap<Plans, PlanDropdownViewModel>()
            //    .ForMember(d => d.PlanId, opt => opt.MapFrom(s => s.Id))
            //        .ForMember(d => d.PlanName, opt => opt.MapFrom(s => s.Name));

        }

    }
}
